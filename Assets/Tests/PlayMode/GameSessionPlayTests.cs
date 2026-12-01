using System.Collections;
using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 1 task 3: new game wakes at the cradle and saves; death drops a gene shell and respawns; continue restores the save.
    public class GameSessionPlayTests
    {
        private GameSession _session;
        private PlayerController _player;
        private Rigidbody2D _body;
        private string _dir;

        [UnitySetUp]
        public IEnumerator StartNewGame()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _session = Services.Get<GameSession>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneSessionTest_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _body = _player.GetComponent<Rigidbody2D>();
            yield return _session.StartNew(0, "Room_Test_01", "C1");
        }

        [TearDown]
        public void DeleteSaves()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private Vector2 CradlePosition() =>
            Services.Get<RoomService>().Current.FindAll<GeneCradle>().Single(c => c.Id == "C1").transform.position;

        private IEnumerator Die()
        {
            _player.GetComponent<Health>().TakeDamage(new DamageInfo(999, Vector2.right));
            yield return null;
            var start = Time.time;
            while (_session.IsRespawning)
            {
                Assert.Less(Time.time - start, 5f, "never respawned");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator StartNew_WakesAtCradle_FullHealth_Saved()
        {
            Assert.AreEqual(CradlePosition(), _body.position);
            Assert.AreEqual(_player.Profile.BaseHealth, _player.GetComponent<Health>().Current);
            Assert.IsTrue(_session.SlotExists(0));
            CollectionAssert.Contains(_session.Data.ExploredRooms, "Room_Test_01");
            yield break;
        }

        [UnityTest]
        public IEnumerator Death_DropsShellAndRespawnsAtCradle_ShellGivesItBack()
        {
            _session.Data.Biomass = 12;
            _session.Data.Dna = 3;
            _body.position = new Vector2(5f, 2f);
            yield return Die();

            Assert.AreEqual(CradlePosition(), _body.position);
            Assert.AreEqual(_session.Data.MaxHealth, _player.GetComponent<Health>().Current);
            Assert.AreEqual((0, 0), (_session.Data.Biomass, _session.Data.Dna));
            Assert.IsTrue(_session.Data.HasShell);
            Assert.AreEqual(new Vector2(5f, 2f), _session.Data.Shell.Position);

            var shell = Object.FindAnyObjectByType<GeneShell>();
            Assert.IsNotNull(shell, "shell spawned in the room");
            _body.position = shell.transform.position;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            Assert.AreEqual((12, 3), (_session.Data.Biomass, _session.Data.Dna));
            Assert.IsFalse(_session.Data.HasShell);
        }

        [UnityTest]
        public IEnumerator DyingAgainBeforePickup_LosesTheShell()
        {
            _session.Data.Dna = 3;
            _body.position = new Vector2(5f, 2f);
            yield return Die();
            _body.position = new Vector2(-5f, -4f);
            yield return Die();

            Assert.IsFalse(_session.Data.HasShell);
            Assert.AreEqual(0, _session.Data.Dna);
        }

        [UnityTest]
        public IEnumerator DeadBody_DoesNotMoveOrTouchAnything_UntilRespawn()
        {
            _session.Data.Dna = 3;
            _body.position = new Vector2(5f, 2f);
            yield return Die(); // old shell (3 DNA) now lies at (5, 2)

            _session.Data.Dna = 2;
            _body.position = new Vector2(5f, 2f); // die right on the old shell
            _player.GetComponent<Health>().TakeDamage(new DamageInfo(999, Vector2.right));
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(new Vector2(5f, 2f), _body.position, "no knockback drift while dead");
            Assert.IsTrue(_session.Data.HasShell, "the new shell is not picked up by the dead body");
            Assert.AreEqual(2, _session.Data.Shell.Dna);
            Assert.AreEqual(0, _session.Data.Dna);
            while (_session.IsRespawning) yield return null;
        }

        [UnityTest]
        public IEnumerator Continue_RestoresAbilitiesAndCradle()
        {
            Services.Get<EvolutionService>().UnlockAbility("myomere_dash");
            _session.Save();
            Services.Get<EvolutionService>().Bind(new SaveData());
            Assert.IsFalse(Services.Get<EvolutionService>().HasAbility("myomere_dash"));

            yield return _session.Continue(0);
            Assert.IsTrue(Services.Get<EvolutionService>().HasAbility("myomere_dash"));
            Assert.IsTrue(_player.GetComponent<MyomereDash>().enabled, "player abilities refresh on load");
            Assert.AreEqual(CradlePosition(), _body.position);
        }
    }
}
