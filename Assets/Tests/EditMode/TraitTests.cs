using Gene.Core;
using Gene.Evolution;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class TraitTests
    {
        private const float Tolerance = 1e-5f;
        private EventBus _bus;
        private EvolutionService _evolution;
        private TraitData _shell, _soft, _jaw;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _shell = EconomyTestData.MineralShell();
            _soft = EconomyTestData.SoftBody();
            _jaw = EconomyTestData.JawTeeth();
            _evolution = new EvolutionService(_bus, new SaveData { ChapterId = "ch1", Dna = 10 }, new[] { _shell, _soft, _jaw }, EconomyTestData.Rules());
        }

        [Test]
        public void Buy_SpendsDna_NotWhenShort_NotTwice()
        {
            Assert.IsTrue(_evolution.Buy(_shell));
            Assert.AreEqual(6, _evolution.Dna);
            Assert.IsTrue(_evolution.Owns("mineral_shell"));

            Assert.IsFalse(_evolution.Buy(_shell), "already owned");
            Assert.AreEqual(6, _evolution.Dna);

            Assert.IsTrue(_evolution.Buy(_jaw));
            Assert.IsFalse(_evolution.Buy(_soft), "only 2 DNA left");
            Assert.AreEqual(2, _evolution.Dna);
            Assert.IsFalse(_evolution.Owns("soft_body"));
        }

        [Test]
        public void WrongChapter_CannotBuyOrEquip()
        {
            var old = EconomyTestData.Trait("old_trait", TraitSlot.Sense, "ch0");
            Assert.IsFalse(_evolution.CanEquip(old));
            Assert.IsFalse(_evolution.Buy(old));
            Assert.AreEqual(10, _evolution.Dna);

            _evolution.Data.OwnedTraits.Add("old_trait"); // e.g. bought in the previous chapter
            Assert.IsFalse(_evolution.Equip(old));
            Assert.IsFalse(_evolution.IsEquipped("old_trait"));
        }

        [Test]
        public void Equip_NeedsOwnership_AndReplacesSameSlot()
        {
            Assert.IsFalse(_evolution.Equip(_shell), "not owned");

            _evolution.Buy(_shell);
            _evolution.Buy(_soft);
            Assert.IsTrue(_evolution.Equip(_shell));
            Assert.IsTrue(_evolution.Equip(_soft)); // same slot (Defense)

            Assert.IsFalse(_evolution.IsEquipped("mineral_shell"));
            Assert.IsTrue(_evolution.IsEquipped("soft_body"));
            CollectionAssert.AreEquivalent(new[] { "soft_body" }, _evolution.Data.EquippedTraits);

            _evolution.Unequip("soft_body");
            Assert.IsFalse(_evolution.IsEquipped("soft_body"));
        }

        [Test]
        public void Stats_FollowEquippedTraits_AndTraitsChangedFires()
        {
            _evolution.AddDna(2); // 3 traits × 4 DNA
            var changed = 0;
            _bus.Subscribe<TraitsChanged>(e => changed++);
            Assert.AreEqual(1f, _evolution.Stats.SwimSpeedMultiplier, Tolerance);

            _evolution.Buy(_soft);
            _evolution.Equip(_soft);
            Assert.AreEqual(1.2f, _evolution.Stats.SwimSpeedMultiplier, Tolerance);
            Assert.AreEqual(0.1f, _evolution.Stats.DashInvulnBonus, Tolerance);

            _evolution.Buy(_shell);
            _evolution.Equip(_shell);
            Assert.AreEqual(0.85f, _evolution.Stats.SwimSpeedMultiplier, Tolerance);
            Assert.AreEqual(1, _evolution.Stats.Armor);
            Assert.AreEqual(0f, _evolution.Stats.DashInvulnBonus, Tolerance);

            Assert.AreEqual(0, _evolution.Stats.BiteDamage);
            _evolution.Buy(_jaw);
            _evolution.Equip(_jaw);
            Assert.AreEqual(8, _evolution.Stats.BiteDamage);
            Assert.AreEqual(6, changed, "each Buy and each Equip");
        }

        [Test]
        public void OwnedButNotEquipped_GivesNothing()
        {
            _evolution.Buy(_jaw);
            Assert.AreEqual(0, _evolution.Stats.BiteDamage);
        }

        [Test]
        public void OldChapterTraits_KeepOnlyLegacyShare_AndNeverChangeTheBite()
        {
            _evolution.Bind(new SaveData
            {
                ChapterId = "ch2",
                OwnedTraits = { "mineral_shell", "jaw_teeth" },
                EquippedTraits = { "mineral_shell", "jaw_teeth" },
            });

            var stats = _evolution.Stats;
            Assert.AreEqual(1f + (0.85f - 1f) * 0.25f, stats.SwimSpeedMultiplier, Tolerance);
            Assert.AreEqual(0, stats.Armor, "0.25 armor rounds down");
            Assert.AreEqual(0, stats.BiteDamage, "legacy does not change bite damage");
            Assert.IsFalse(_evolution.CanEquip(_shell));
        }

        [Test]
        public void Bind_RebuildsCachedStats()
        {
            _evolution.Buy(_shell);
            _evolution.Equip(_shell);
            Assert.AreEqual(1, _evolution.Stats.Armor);

            _evolution.Bind(new SaveData { ChapterId = "ch1" });

            Assert.AreEqual(0, _evolution.Stats.Armor);
            Assert.AreEqual(1f, _evolution.Stats.SwimSpeedMultiplier, Tolerance);
        }
    }
}
