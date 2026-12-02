using System.Collections;
using System.IO;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 4b: the world event components. Timings in the test WorldRules are small so each test runs in about a second.
    public class WorldEventPlayTests : BossTestBase
    {
        private static readonly Vector2 Origin = new(300f, 60f); // away from the parked player and from other tests' objects
        private WorldRules _world;
        private CombatRules _combat;
        private EvolutionService _evolution;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            _world = Make<WorldRules>(("_dnaCacheAmount", 2), ("_matCollapseDelay", 0.4f), ("_h2sDamagePeriod", 0.3f), ("_mudslideSpeed", 5f));
            _combat = Make<CombatRules>(("_envDamage", 1));
            _evolution = Services.Get<EvolutionService>();
            yield break;
        }

        // Built inactive so the fields are set before Awake runs.
        private T Spawn<T>(Vector2 at, Vector2 size, bool trigger, params (string field, object value)[] fields) where T : Component
        {
            var go = new GameObject(typeof(T).Name);
            go.SetActive(false);
            go.transform.position = at;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.isTrigger = trigger;
            var component = go.AddComponent<T>();
            Fill(component, fields);
            _spawned.Add(go);
            go.SetActive(true);
            return component;
        }

        private GameObject Plain(string name, Vector2 at)
        {
            var go = new GameObject(name);
            go.transform.position = at;
            _spawned.Add(go);
            return go;
        }

        private IEnumerator Steps(int count)
        {
            for (var i = 0; i < count; i++) yield return new WaitForFixedUpdate();
        }

        private IEnumerator MovePlayerTo(Vector2 at)
        {
            _playerBody.position = at;
            _playerBody.linearVelocity = Vector2.zero;
            yield return Steps(4);
        }

        private AbilityData Ability(string id) => Make<AbilityData>(("_id", id));

        [UnityTest]
        public IEnumerator DnaCache_GivesDnaOnce_StaysGoneAfterRestart()
        {
            var cache = Spawn<DnaCache>(Origin, Vector2.one * 2f, true, ("_id", "sec1"), ("_rules", _world));
            yield return MovePlayerTo(Origin);

            Assert.AreEqual(2, _evolution.Dna);
            CollectionAssert.Contains(_evolution.Data.CollectedSecrets, "sec1");
            Assert.IsFalse(cache.gameObject.activeSelf);

            var again = Spawn<DnaCache>(Origin + Vector2.right * 10f, Vector2.one, true, ("_id", "sec1"), ("_rules", _world));
            yield return Steps(2);
            Assert.IsFalse(again.gameObject.activeSelf, "already collected: gone on Start");
            Assert.AreEqual(2, _evolution.Dna);
        }

        [UnityTest]
        public IEnumerator AbilityShrine_UnlocksOnce_AndDimsItsGlow()
        {
            var glow = Plain("Glow", Origin);
            var shrine = Spawn<AbilityShrine>(Origin, Vector2.one * 2f, true, ("_ability", Ability("test_gills")), ("_glow", glow));
            var unlocked = 0;
            var bus = Services.Get<EventBus>();
            void Count(AbilityUnlocked e) => unlocked++;
            bus.Subscribe<AbilityUnlocked>(Count);
            yield return MovePlayerTo(Origin);
            yield return MovePlayerTo(Far);
            yield return MovePlayerTo(Origin);
            bus.Unsubscribe<AbilityUnlocked>(Count);

            Assert.IsTrue(_evolution.HasAbility("test_gills"));
            Assert.AreEqual(1, unlocked);
            Assert.IsFalse(glow.activeSelf);
            Assert.IsNotNull(shrine);
        }

        [UnityTest]
        public IEnumerator ShortcutDoor_OpensOnBossDefeated_AndOnStartIfAlreadyBeaten()
        {
            var blocker = Plain("Blocker", Origin);
            Spawn<ShortcutDoor>(Origin, Vector2.one, true, ("_bossId", "amplectobelua"), ("_blocker", blocker));
            var bus = Services.Get<EventBus>();
            bus.Raise(new BossDefeated("hurdia"));
            Assert.IsTrue(blocker.activeSelf, "another boss does not open it");
            bus.Raise(new BossDefeated("amplectobelua"));
            Assert.IsFalse(blocker.activeSelf);

            _evolution.Data.DefeatedBosses.Add("anomalocaris");
            var second = Plain("Blocker2", Origin);
            var door = Spawn<ShortcutDoor>(Origin, Vector2.one, true, ("_bossId", "anomalocaris"), ("_blocker", second));
            yield return null;
            Assert.IsFalse(second.activeSelf);
            Assert.AreEqual("anomalocaris", door.BossId);
        }

        [UnityTest]
        public IEnumerator CollapsingMat_FallsAfterTheDelay_NotBefore()
        {
            var mat = Spawn<CollapsingMat>(Origin, new Vector2(4f, 1f), false, ("_rules", _world));
            mat.gameObject.AddComponent<SpriteRenderer>();
            var collider = mat.GetComponent<Collider2D>();
            yield return MovePlayerTo(Origin); // overlapping: physics pushes the player out and reports the contact
            yield return new WaitForSeconds(0.15f);
            Assert.IsTrue(collider.enabled, "still standing before the delay");
            yield return new WaitForSeconds(0.45f);
            Assert.IsFalse(collider.enabled);
            Assert.IsFalse(mat.GetComponent<SpriteRenderer>().enabled);
        }

        [UnityTest]
        public IEnumerator ToxicZone_HurtsAfterOnePeriod_NotOnEntry()
        {
            Spawn<ToxicZone>(Origin, Vector2.one * 6f, true, ("_rules", _world), ("_combat", _combat));
            var before = _playerHealth.Current;
            yield return MovePlayerTo(Origin);
            Assert.AreEqual(before, _playerHealth.Current, "no damage on entry");
            yield return new WaitForSeconds(0.45f);
            Assert.AreEqual(before - 1, _playerHealth.Current, "one hit after one period");
        }

        [UnityTest]
        public IEnumerator Mudslide_MovesAtSpeed_StopsAtEnd_HurtsOnTouch()
        {
            var wall = Plain("Wall", Origin + new Vector2(-3f, 0f));
            wall.layer = LayerMask.NameToLayer("EnemyAttack");
            var wallBox = wall.AddComponent<BoxCollider2D>();
            wallBox.isTrigger = true;
            wallBox.size = new Vector2(1f, 4f);
            var slide = Spawn<Mudslide>(Origin, Vector2.one * 2f, true, ("_rules", _world), ("_combat", _combat), ("_wall", wall.transform),
                ("_endX", 0f), ("_direction", Vector2.right));
            wall.transform.SetParent(slide.transform, true);
            var before = _playerHealth.Current;
            var started = 0;
            var ended = 0;
            var bus = Services.Get<EventBus>();
            void OnStart(MudslideStarted e) => started++;
            void OnEnd(MudslideEnded e) => ended++;
            bus.Subscribe<MudslideStarted>(OnStart);
            bus.Subscribe<MudslideEnded>(OnEnd);

            yield return Steps(5);
            Assert.AreEqual(-3f, wall.transform.localPosition.x, 1e-4f, "idle until the player enters the start trigger");

            yield return MovePlayerTo(Origin);
            var x0 = wall.transform.localPosition.x;
            var t0 = Time.time;
            yield return new WaitForSeconds(0.2f);
            var speed = (wall.transform.localPosition.x - x0) / (Time.time - t0);
            Assert.AreEqual(_world.MudslideSpeed, speed, 0.5f);

            yield return new WaitForSeconds(0.8f);
            bus.Unsubscribe<MudslideStarted>(OnStart);
            bus.Unsubscribe<MudslideEnded>(OnEnd);
            Assert.AreEqual(0f, wall.transform.localPosition.x, 1e-4f, "stops at _endX");
            Assert.AreEqual(1, started);
            Assert.AreEqual(1, ended);
            Assert.Less(_playerHealth.Current, before, "the front reached the player");
        }

        [UnityTest]
        public IEnumerator LightDoor_OpensOnlyWhenAllPlatesAreLit()
        {
            var a = Spawn<LightPlate>(Origin, Vector2.one * 2f, true);
            var b = Spawn<LightPlate>(Origin + Vector2.right * 10f, Vector2.one * 2f, true);
            var blocker = Plain("Blocker", Origin + Vector2.up * 10f);
            Spawn<LightDoor>(Origin + Vector2.up * 10f, Vector2.one, true, ("_plates", new[] { a, b }), ("_blocker", blocker));

            var jelly = Make<EnemyData>(("_id", "ctenophore"), ("_maxHealth", 10), ("_speed", 0f), ("_detectRange", 0f), ("_knockbackFactor", 0f));
            Jelly(jelly, Origin);
            yield return Steps(5);
            Assert.IsTrue(a.IsLit);
            Assert.IsFalse(b.IsLit);
            Assert.IsTrue(blocker.activeSelf, "one plate of two");

            Jelly(jelly, Origin + Vector2.right * 10f);
            yield return Steps(5);
            Assert.IsFalse(blocker.activeSelf);
        }

        [UnityTest]
        public IEnumerator LightDoor_StaysOpen_AfterASaveReload()
        {
            var session = Services.Get<GameSession>();
            var dir = Path.Combine(Path.GetTempPath(), "GeneLightDoor_" + System.Guid.NewGuid().ToString("N"));
            session.SaveDirectory = dir;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            yield return session.StartNew(0, "Room_Test_01", "C1");
            try
            {
                var plate = Spawn<LightPlate>(Origin, Vector2.one * 2f, true);
                var blocker = Plain("Blocker", Origin + Vector2.up * 10f);
                Spawn<LightDoor>(Origin + Vector2.up * 10f, Vector2.one, true, ("_id", "light_T"), ("_plates", new[] { plate }), ("_blocker", blocker));
                Jelly(Make<EnemyData>(("_id", "ctenophore"), ("_maxHealth", 10), ("_speed", 0f), ("_detectRange", 0f), ("_knockbackFactor", 0f)), Origin);
                yield return Steps(5);
                Assert.IsFalse(blocker.activeSelf, "lit");

                yield return session.Continue(0); // reads the slot back from disk
                CollectionAssert.Contains(session.Data.OpenedDoors, "light_T");

                var unlit = Spawn<LightPlate>(Origin + Vector2.right * 30f, Vector2.one, true);
                var blocker2 = Plain("Blocker2", Origin + Vector2.up * 20f);
                Spawn<LightDoor>(Origin + Vector2.up * 20f, Vector2.one, true, ("_id", "light_T"), ("_plates", new[] { unlit }), ("_blocker", blocker2));
                yield return Steps(3);
                Assert.IsFalse(blocker2.activeSelf, "opened from the save on Start, plates unlit");
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        private void Jelly(EnemyData data, Vector2 at)
        {
            var go = new GameObject("Jelly") { layer = LayerMask.NameToLayer("EnemyBody") };
            go.SetActive(false);
            go.transform.position = at;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            Fill(go.AddComponent<Enemy>(), ("_data", data), ("_rules", _rules));
            _spawned.Add(go);
            go.SetActive(true);
        }

        [UnityTest]
        public IEnumerator BackgroundPass_RemovesTheEatenAsTheShadowPasses()
        {
            var shadow = Plain("Shadow", Origin + new Vector2(-10f, 5f));
            var early = Plain("Early", Origin + new Vector2(-5f, 5f));
            var late = Plain("Late", Origin + new Vector2(9f, 5f));
            Spawn<BackgroundPass>(Origin, Vector2.one * 2f, true, ("_shadow", shadow.transform), ("_from", Origin + new Vector2(-10f, 5f)),
                ("_to", Origin + new Vector2(10f, 5f)), ("_duration", 1f), ("_eaten", new[] { early, late }));
            yield return MovePlayerTo(Origin);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(early.activeSelf, "passed at x = -5");
            Assert.IsTrue(late.activeSelf, "the shadow has not reached x = 9 yet");
            yield return new WaitForSeconds(0.8f);
            Assert.IsFalse(late.activeSelf);
        }
    }
}
