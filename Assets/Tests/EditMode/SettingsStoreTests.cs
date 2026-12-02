using System;
using System.IO;
using Gene.Combat;
using Gene.Core;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // UI-4: settings.json round trip, tolerance of missing/old/broken files, and the assist damage rule.
    public class SettingsStoreTests
    {
        private string _dir;
        private string _path;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "GeneSettingsTest_" + Guid.NewGuid().ToString("N"));
            _path = Path.Combine(_dir, "settings.json"); // folder does not exist yet: Save creates it
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [Test]
        public void Save_ThenLoad_RoundTripsEveryKind()
        {
            var store = new SettingsStore(_path);
            var data = new SettingsData { MasterVolume = 0.3f, Fullscreen = false, ResolutionWidth = 1280, ResolutionHeight = 720, FpsCap = 60, ShakePercent = 40, Language = "en", BindingOverrides = "{\"bindings\":[]}", HalfDamage = true, SlowGame = true, ColorBlindMode = 2 };
            store.Save(data);

            var loaded = store.Load();

            Assert.AreEqual(0.3f, loaded.MasterVolume);
            Assert.IsFalse(loaded.Fullscreen);
            Assert.AreEqual(1280, loaded.ResolutionWidth);
            Assert.AreEqual(60, loaded.FpsCap);
            Assert.AreEqual(40, loaded.ShakePercent);
            Assert.AreEqual("en", loaded.Language);
            Assert.AreEqual("{\"bindings\":[]}", loaded.BindingOverrides);
            Assert.IsTrue(loaded.HalfDamage);
            Assert.IsTrue(loaded.SlowGame);
            Assert.AreEqual(2, loaded.ColorBlindMode);
        }

        [Test]
        public void Load_MissingFile_GivesDefaults()
        {
            var loaded = new SettingsStore(_path).Load();

            Assert.AreEqual(1f, loaded.MasterVolume);
            Assert.IsTrue(loaded.Fullscreen);
            Assert.AreEqual(100, loaded.ShakePercent);
            Assert.IsFalse(loaded.HalfDamage);
            Assert.AreEqual("", loaded.Language);
        }

        [Test]
        public void Load_OldFileWithFewerFields_KeepsDefaultsForTheRest()
        {
            Directory.CreateDirectory(_dir);
            File.WriteAllText(_path, "{\"MasterVolume\":0.5,\"Language\":\"vi\"}");

            var loaded = new SettingsStore(_path).Load();

            Assert.AreEqual(0.5f, loaded.MasterVolume);
            Assert.AreEqual("vi", loaded.Language);
            Assert.AreEqual(1f, loaded.MusicVolume);
            Assert.AreEqual(100, loaded.ShakePercent);
            Assert.IsTrue(loaded.FlashEnabled);
        }

        [Test]
        public void Load_BrokenFile_GivesDefaultsWithoutThrowing()
        {
            Directory.CreateDirectory(_dir);
            File.WriteAllText(_path, "{ not json");

            var loaded = new SettingsStore(_path).Load();

            Assert.AreEqual(1f, loaded.MasterVolume);
        }

        [TestCase(4, 0.5f, 2)]
        [TestCase(3, 0.5f, 2)] // rounds up: assist never makes a hit free
        [TestCase(1, 0.5f, 1)] // never below 1
        [TestCase(5, 1f, 5)]   // 1 = assist off
        public void AssistScale_HalvesDamage_NeverBelowOne(int amount, float scale, int expected)
        {
            Assert.AreEqual(expected, HealthModel.Scale(amount, scale));
        }
    }
}
