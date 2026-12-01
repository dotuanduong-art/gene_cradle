using System.IO;
using Gene.Core;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // Phase 1 task 3 (QA Plan "Save"): round trip, backup of the previous save, corrupt file falls back to .bak.
    public class SaveStoreTests
    {
        private string _dir;
        private SaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "GeneSaveTest_" + System.Guid.NewGuid().ToString("N"));
            _store = new SaveStore(_dir);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_dir, true);

        private static SaveData Sample(int dna) => new()
        {
            ChapterId = "ch1", CradleRoom = "Room_V1_01", CradleId = "C1", MaxHealth = 7, Biomass = 12, Dna = dna,
            Abilities = { "myomere_dash" }, ExploredRooms = { "Room_V1_01", "Room_V1_02" },
            HasShell = true, Shell = new GeneShellData { Room = "Room_V1_02", Position = new Vector2(3f, -1.5f), Biomass = 4, Dna = 1 },
            PlayTimeSeconds = 125.5f,
        };

        [Test]
        public void SaveThenLoad_GivesIdenticalData()
        {
            _store.Save(1, Sample(3));
            Assert.IsTrue(_store.TryLoad(1, out var loaded));
            Assert.AreEqual(JsonUtility.ToJson(Sample(3)), JsonUtility.ToJson(loaded));
        }

        [Test]
        public void SlotsAreSeparate_MissingSlotFails()
        {
            _store.Save(0, Sample(1));
            Assert.IsTrue(_store.Exists(0));
            Assert.IsFalse(_store.Exists(2));
            Assert.IsFalse(_store.TryLoad(2, out _));
        }

        [Test]
        public void SecondSave_KeepsFirstAsBackup_CorruptMainFallsBackToIt()
        {
            _store.Save(0, Sample(1));
            _store.Save(0, Sample(2));
            File.WriteAllText(Path.Combine(_dir, "slot0.json"), "{ \"Version\": 1, \"Dna\": "); // torn write

            Assert.IsTrue(_store.TryLoad(0, out var loaded));
            Assert.AreEqual(1, loaded.Dna, "the previous save, from .bak");
        }

        [Test]
        public void EmptyOrFutureVersionMainFile_FallsBackToBackup()
        {
            _store.Save(0, Sample(1));
            _store.Save(0, Sample(2));
            File.WriteAllText(Path.Combine(_dir, "slot0.json"), "");
            Assert.IsTrue(_store.TryLoad(0, out var loaded));
            Assert.AreEqual(1, loaded.Dna);

            File.WriteAllText(Path.Combine(_dir, "slot0.json"), JsonUtility.ToJson(new SaveData { Version = SaveData.CurrentVersion + 1 }));
            Assert.IsTrue(_store.TryLoad(0, out loaded));
            Assert.AreEqual(1, loaded.Dna);
        }

        [Test]
        public void Delete_RemovesSlotAndBackup()
        {
            _store.Save(0, Sample(1));
            _store.Save(0, Sample(2));
            _store.Delete(0);
            Assert.IsFalse(_store.Exists(0));
        }

        [Test]
        public void Save_WhenTheFileIsLockedForAMoment_RetriesAndSucceeds()
        {
            _store.Save(1, Sample(1));
            var main = Path.Combine(_dir, "slot1.json");
            var holder = new FileStream(main, FileMode.Open, FileAccess.Read, FileShare.None);
            var release = System.Threading.Tasks.Task.Delay(30).ContinueWith(_ => holder.Dispose());
            _store.Save(1, Sample(2));
            release.Wait();
            Assert.IsTrue(_store.TryLoad(1, out var loaded));
            Assert.AreEqual(2, loaded.Dna);
            Assert.IsFalse(File.Exists(main + ".tmp"), "no temp file left");
        }
    }
}
