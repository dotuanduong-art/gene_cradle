using System;
using System.IO;
using Gene.Core;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // UI-1: "Continue" picks the slot written last.
    public class SaveStoreRecentTests
    {
        private string _dir;
        private SaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "GeneRecentTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            _store = new SaveStore(_dir);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_dir, true);

        [Test]
        public void MostRecentSlot_IsMinusOneWhenNoSave()
        {
            Assert.AreEqual(-1, _store.MostRecentSlot());
        }

        [Test]
        public void MostRecentSlot_IsTheNewestFile()
        {
            _store.Save(0, new SaveData { ChapterId = "ch1" });
            _store.Save(2, new SaveData { ChapterId = "ch1" });
            File.SetLastWriteTimeUtc(Path.Combine(_dir, "slot0.json"), DateTime.UtcNow.AddHours(1));
            Assert.AreEqual(0, _store.MostRecentSlot());
            File.SetLastWriteTimeUtc(Path.Combine(_dir, "slot2.json"), DateTime.UtcNow.AddHours(2));
            Assert.AreEqual(2, _store.MostRecentSlot());
        }

        [Test]
        public void Deaths_SurvivesSaveAndLoad_AndOldFilesReadAsZero()
        {
            _store.Save(1, new SaveData { ChapterId = "ch1", Deaths = 4 });
            Assert.IsTrue(_store.TryLoad(1, out var data));
            Assert.AreEqual(4, data.Deaths);
            File.WriteAllText(Path.Combine(_dir, "slot0.json"), "{\"Version\":1,\"ChapterId\":\"ch1\"}");
            Assert.IsTrue(_store.TryLoad(0, out var old));
            Assert.AreEqual(0, old.Deaths);
        }
    }
}
