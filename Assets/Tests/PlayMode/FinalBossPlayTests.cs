using System.Collections;
using System.Collections.Generic;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 3 task 8b: the Amplectobelua pair (enrage when the partner dies), Anomalocaris's three phases, the chapter ending.
    public class FinalBossPlayTests : BossTestBase
    {
        private Amplectobelua SpawnAmplectobelua(EnemyData data, Vector2 at, Amplectobelua partner = null) =>
            SpawnBoss<Amplectobelua>(data, at,
                new[] { Attack("amplectobelua_cross"), Attack("amplectobelua_enrage", phase: 2, from: -1f) },
                ("_arenaWidth", 20f), ("_partner", partner));

        private Anomalocaris SpawnAnomalocaris(EnemyData data, Vector2 at, GameObject darkness, Transform hypoxiaLine, bool secondPattern = false)
        {
            var mouth = new GameObject("Mouth").transform;
            _spawned.Add(mouth.gameObject);
            var boss = SpawnBoss<Anomalocaris>(data, at, new[]
                {
                    Attack("anomalocaris_charge"), Attack("anomalocaris_claw_sweep"),
                    Attack("anomalocaris_dark_strike", phase: 2, from: 0.66f), Attack("anomalocaris_grab", phase: 2, from: 0.66f),
                    Attack("anomalocaris_triple_charge", phase: 3, from: 0.33f), Attack("anomalocaris_oxygen_chase", phase: 3, from: 0.33f, windup: 0f, damage: 0),
                },
                ("_arenaWidth", 20f), ("_mouth", mouth), ("_clawCenter", new Vector2(1.5f, 0f)), ("_clawSize", new Vector2(3f, 2f)),
                ("_grabCenter", new Vector2(1.5f, 0f)), ("_grabSize", new Vector2(3f, 1.5f)), ("_darkness", darkness),
                ("_hypoxiaLine", hypoxiaLine), ("_second", secondPattern));
            mouth.SetParent(boss.transform, false);
            return boss;
        }

        private GameObject NewObject(string name)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            return go;
        }

        private IEnumerator SampleMaxSpeed(Rigidbody2D body, float seconds, List<float> result)
        {
            var max = 0f;
            var end = Time.time + seconds;
            while (Time.time < end)
            {
                max = Mathf.Max(max, body.linearVelocity.magnitude);
                yield return new WaitForFixedUpdate();
            }
            result.Add(max);
        }

        [UnityTest]
        public IEnumerator Amplectobelua_WhenThePartnerDies_TheSurvivorChargesFaster()
        {
            const float speed = 4f;
            var data = Data(speed: speed, recovery: 5f);
            var dead = SpawnAmplectobelua(data, Far + new Vector2(0f, 10f));
            var survivor = SpawnAmplectobelua(data, Far + new Vector2(-6f, 0f), dead);
            dead.GetComponent<Health>().TakeDamage(new DamageInfo(999, Vector2.right));
            yield return null;
            survivor.Engage(PlayerHurtbox);

            var max = new List<float>();
            yield return SampleMaxSpeed(survivor.GetComponent<Rigidbody2D>(), 1f, max);
            Assert.AreEqual(speed * _bossRules.ChargeSpeedFactor * _bossRules.AmplectobeluaEnrageSpeed, max[0], 0.05f);
        }

        [UnityTest]
        public IEnumerator Amplectobelua_WithThePartnerAlive_ChargesAtNormalSpeed()
        {
            const float speed = 4f;
            var data = Data(speed: speed, recovery: 5f);
            var partner = SpawnAmplectobelua(data, Far + new Vector2(0f, 10f));
            var boss = SpawnAmplectobelua(data, Far + new Vector2(-6f, 0f), partner);
            boss.Engage(PlayerHurtbox);

            var max = new List<float>();
            yield return SampleMaxSpeed(boss.GetComponent<Rigidbody2D>(), 1f, max);
            Assert.AreEqual(speed * _bossRules.ChargeSpeedFactor, max[0], 0.05f);
        }

        [UnityTest]
        public IEnumerator Anomalocaris_DarknessOnInPhaseTwo_OffInPhaseThree()
        {
            var darkness = NewObject("Darkness");
            darkness.SetActive(false);
            var boss = SpawnAnomalocaris(Data(health: 100), Far + new Vector2(-6f, 0f), darkness, NewObject("Line").transform);
            var health = boss.GetComponent<Health>();

            health.TakeDamage(new DamageInfo(40, Vector2.right));
            yield return null;
            Assert.AreEqual(2, boss.Phase);
            Assert.IsTrue(darkness.activeSelf, "phase 2 darkens the arena");

            health.TakeDamage(new DamageInfo(30, Vector2.right));
            yield return null;
            Assert.AreEqual(3, boss.Phase);
            Assert.IsFalse(darkness.activeSelf, "the mud settles in phase 3");
        }

        [UnityTest]
        public IEnumerator Anomalocaris_TripleCharge_LosesABurrowedPlayer()
        {
            var boss = SpawnAnomalocaris(Data(health: 100, recovery: 5f), Far + new Vector2(-6f, 0f), null, NewObject("Line").transform);
            boss.GetComponent<Health>().TakeDamage(new DamageInfo(70, Vector2.right));
            PlayerHurtbox.Hidden = true;
            try
            {
                var start = boss.transform.position;
                boss.Engage(PlayerHurtbox);
                yield return new WaitForSeconds(1.5f);
                Assert.Less(Vector2.Distance(start, boss.transform.position), 0.1f, "stood still searching");
                Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);
            }
            finally { PlayerHurtbox.Hidden = false; }
        }

        [UnityTest]
        public IEnumerator Anomalocaris_ChasingIntoLowOxygen_TiresAndIsStunned()
        {
            _bossRules = Make<BossRules>(("_chargeSpeedFactor", 2.5f), ("_grabHoldTime", 0.6f), ("_grabEscapePresses", 3),
                ("_anomalocarisOxygenTime", 0.5f));
            var line = NewObject("Line").transform;
            line.position = Far + new Vector2(0f, 50f); // the whole test area is below the line
            var boss = SpawnAnomalocaris(Data(health: 100, recovery: 5f), Far + new Vector2(-6f, 0f), null, line, secondPattern: true);
            boss.GetComponent<Health>().TakeDamage(new DamageInfo(70, Vector2.right));
            boss.Engage(PlayerHurtbox);

            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(boss.IsStunned, "still chasing");
            yield return new WaitForSeconds(0.4f);
            Assert.IsTrue(boss.IsStunned, "exhausted after the oxygen time below the line");
        }

        [UnityTest]
        public IEnumerator Anomalocaris_AfterTheChaseEndsInAStun_TheNextPatternIsTheTripleCharge()
        {
            const float speed = 4f;
            _bossRules = Make<BossRules>(("_chargeSpeedFactor", 2.5f), ("_grabHoldTime", 0.6f), ("_grabEscapePresses", 3),
                ("_anomalocarisOxygenTime", 0.5f));
            var line = NewObject("Line").transform;
            line.position = Far + new Vector2(0f, 50f);
            var boss = SpawnAnomalocaris(Data(health: 100, speed: speed, recovery: 0.2f), Far + new Vector2(-12f, 0f), null, line, secondPattern: true);
            boss.GetComponent<Health>().TakeDamage(new DamageInfo(70, Vector2.right));
            boss.Engage(PlayerHurtbox);

            yield return new WaitForSeconds(0.7f);
            Assert.IsTrue(boss.IsStunned, "the chase ended in exhaustion");
            var max = new List<float>();
            yield return SampleMaxSpeed(boss.GetComponent<Rigidbody2D>(), _rules.StunTime + 0.5f, max);
            Assert.AreEqual(speed * _bossRules.ChargeSpeedFactor, max[0], 0.05f, "charged, not chased again");
        }

        [UnityTest]
        public IEnumerator Arena_ThatEndsTheChapter_RaisesChapterCompletedOnTheWin()
        {
            var boss = SpawnAnomalocaris(Data(health: 10), Far + new Vector2(-8f, 6f), null, NewObject("Line").transform);
            var arenaGo = new GameObject("Arena", typeof(BoxCollider2D));
            arenaGo.SetActive(false);
            arenaGo.transform.position = Far + new Vector2(0f, 20f);
            var box = arenaGo.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(4f, 4f);
            Fill(arenaGo.AddComponent<BossArena>(), ("_bossId", "anomalocaris"), ("_bosses", new Boss[] { boss }),
                ("_gates", new GameObject[0]), ("_endsChapter", true));
            _spawned.Add(arenaGo);
            arenaGo.SetActive(true);
            var completed = 0;
            void Record(ChapterCompleted e) => completed++;
            Services.Get<EventBus>().Subscribe<ChapterCompleted>(Record);
            try
            {
                yield return null;
                _playerBody.position = arenaGo.transform.position;
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.IsTrue(boss.IsEngaged);
                boss.GetComponent<Health>().TakeDamage(new DamageInfo(10, Vector2.right));
                yield return null;
                Assert.AreEqual(1, completed);
            }
            finally { Services.Get<EventBus>().Unsubscribe<ChapterCompleted>(Record); }
        }
    }
}
