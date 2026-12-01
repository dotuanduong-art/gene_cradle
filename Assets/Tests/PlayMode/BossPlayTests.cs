using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 3 task 8: the boss loop (telegraph → attack → recover), phases by health, charge, pebbles, grab and mash, stun, the arena.
    public class BossPlayTests : BossTestBase
    {
        [UnityTest]
        public IEnumerator Hurdia_ChargeHitsThePlayer_AndStopsAtAWall()
        {
            var wall = new GameObject("Wall", typeof(BoxCollider2D));
            wall.transform.position = Far + new Vector2(4f, 0f);
            wall.GetComponent<BoxCollider2D>().size = new Vector2(1f, 10f);
            _spawned.Add(wall);
            var hurdia = SpawnHurdia(Data(), Far + new Vector2(-6f, 0f));
            hurdia.Engage(PlayerHurtbox);

            yield return new WaitForSeconds(1.5f);
            Assert.Less(_playerHealth.Current, _playerHealth.Max, "the charge landed");
            Assert.Less(hurdia.transform.position.x, wall.transform.position.x, "stopped at the wall");
        }

        [UnityTest]
        public IEnumerator Hurdia_DigsPebbles_AfterACharge()
        {
            var hurdia = SpawnHurdia(Data(recovery: 0f), Far + new Vector2(-6f, 3f));
            hurdia.Engage(PlayerHurtbox);
            var seen = false;
            for (var t = 0f; t < 4f && !seen; t += Time.deltaTime) // a full charge first (20 units at 10 u/s)
            {
                seen = Object.FindAnyObjectByType<Projectile>();
                yield return null;
            }
            Assert.IsTrue(seen, "pebbles fired");
        }

        [UnityTest]
        public IEnumerator Hurdia_ChargeBlockedBelowItsCentreLine_EndsInsteadOfPushingForever()
        {
            var step = new GameObject("Low step", typeof(BoxCollider2D)); // Default layer, under the wall ray
            step.transform.position = Far + new Vector2(-4.5f, 2.6f);
            step.GetComponent<BoxCollider2D>().size = new Vector2(1f, 0.6f);
            _spawned.Add(step);
            var hurdia = SpawnHurdia(Data(recovery: 0f), Far + new Vector2(-6f, 3f));
            hurdia.Engage(PlayerHurtbox);
            var seen = false;
            for (var t = 0f; t < 1f && !seen; t += Time.deltaTime) // an unblocked charge would take 2 s
            {
                seen = Object.FindAnyObjectByType<Projectile>();
                yield return null;
            }
            Assert.IsTrue(seen, "the stalled charge ended and the dig followed");
        }

        [UnityTest]
        public IEnumerator Phase_RisesWhenHealthFallsPastTheThreshold()
        {
            var hurdia = SpawnHurdia(Data(health: 100), Far + new Vector2(-6f, 3f));
            yield return null;
            var health = hurdia.GetComponent<Health>();
            health.TakeDamage(new DamageInfo(40, Vector2.right));
            Assert.AreEqual(1, hurdia.Phase, "60% left");
            health.TakeDamage(new DamageInfo(15, Vector2.right));
            Assert.AreEqual(2, hurdia.Phase, "45% left");
        }

        [UnityTest]
        public IEnumerator Opabinia_DyingWhileHolding_LetsThePlayerGo()
        {
            var boss = SpawnOpabinia(Data(), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            for (var t = 0f; t < 1f && !Grab.IsHeld; t += Time.fixedDeltaTime) yield return new WaitForFixedUpdate();
            Assert.IsTrue(Grab.IsHeld, "seized");

            boss.GetComponent<Health>().TakeDamage(new DamageInfo(999, Vector2.right));
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(Grab.IsHeld);
            Assert.IsFalse(boss.IsEngaged);
            Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);
        }

        [UnityTest]
        public IEnumerator Opabinia_Grab_HoldsThenBites_AndLetsGo()
        {
            var boss = SpawnOpabinia(Data(), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            var held = false;
            for (var t = 0f; t < 1f && !held; t += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                held = Grab.IsHeld;
            }
            Assert.IsTrue(held, "seized");
            Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);

            yield return new WaitForSeconds(_bossRules.GrabHoldTime + 0.1f);
            Assert.IsFalse(Grab.IsHeld, "let go");
            Assert.AreEqual(_playerHealth.Max - 2, _playerHealth.Current, "bitten for the grab's damage");
        }

        [UnityTest]
        public IEnumerator Opabinia_Grab_MashingBiteBreaksFree_Unhurt()
        {
            var keys = new TestKeys();
            try
            {
                var boss = SpawnOpabinia(Data(recovery: 5f), Far + new Vector2(-2f, 0f)); // no follow-up attack inside the test
                boss.Engage(PlayerHurtbox);
                while (!Grab.IsHeld) yield return new WaitForFixedUpdate();
                for (var i = 0; i < _bossRules.GrabEscapePresses; i++)
                {
                    keys.Queue(Key.J);
                    yield return null;
                    keys.Queue();
                    yield return null;
                }
                Assert.IsFalse(Grab.IsHeld, "broke free");
                yield return new WaitForSeconds(_bossRules.GrabHoldTime);
                Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);
            }
            finally { keys.Remove(); }
        }

        [UnityTest]
        public IEnumerator Grab_MissesADashingPlayer()
        {
            yield return null;
            _player.Context.DashingUntil = Time.time + 1f;
            Assert.IsFalse(Grab.TryGrab(_player.transform, 3));
            _player.Context.DashingUntil = float.NegativeInfinity;
            Assert.IsTrue(Grab.TryGrab(_player.transform, 3));
            Grab.Release();
        }

        [UnityTest]
        public IEnumerator Stun_InterruptsTheGrab_AndReleasesThePlayer()
        {
            var boss = SpawnOpabinia(Data(stun: 5), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            while (!Grab.IsHeld) yield return new WaitForFixedUpdate();

            boss.GetComponent<Health>().TakeDamage(new DamageInfo(5, Vector2.left));
            Assert.IsTrue(boss.IsStunned);
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(Grab.IsHeld);
        }

        [UnityTest]
        public IEnumerator Arena_EngagesAndClosesGates_WinSavesUnlocksAndOpens()
        {
            var hurdia = SpawnHurdia(Data(health: 10), Far + new Vector2(-8f, 6f));
            var gate = new GameObject("Gate");
            _spawned.Add(gate);
#if UNITY_EDITOR
            var reward = UnityEditor.AssetDatabase.LoadAssetAtPath<AbilityData>("Assets/_Project/Data/Abilities/Ability_MyomereDash.asset");
#else
            AbilityData reward = null;
#endif
            var arenaGo = new GameObject("Arena", typeof(BoxCollider2D));
            arenaGo.SetActive(false);
            arenaGo.transform.position = Far + new Vector2(0f, 20f);
            var box = arenaGo.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(4f, 4f);
            var arena = arenaGo.AddComponent<BossArena>();
            Fill(arena, ("_bossId", "hurdia"), ("_bosses", new Boss[] { hurdia }), ("_reward", reward), ("_gates", new[] { gate }));
            _spawned.Add(arenaGo);
            arenaGo.SetActive(true);
            var defeated = new List<string>();
            void Record(BossDefeated e) => defeated.Add(e.BossId);
            Services.Get<EventBus>().Subscribe<BossDefeated>(Record);
            try
            {
                yield return null;
                Assert.IsFalse(gate.activeSelf, "open before the fight");
                Assert.IsFalse(hurdia.IsEngaged);

                _playerBody.position = arenaGo.transform.position;
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.IsTrue(gate.activeSelf, "closed during the fight");
                Assert.IsTrue(hurdia.IsEngaged);

                hurdia.GetComponent<Health>().TakeDamage(new DamageInfo(10, Vector2.right));
                yield return null;
                Assert.IsFalse(gate.activeSelf, "open after the win");
                CollectionAssert.Contains(Services.Get<EvolutionService>().Data.DefeatedBosses, "hurdia");
                Assert.IsTrue(Services.Get<EvolutionService>().HasAbility(reward.Id), "reward");
                CollectionAssert.AreEqual(new[] { "hurdia" }, defeated);
            }
            finally { Services.Get<EventBus>().Unsubscribe<BossDefeated>(Record); }
        }
    }
}
