using Gene.Core;
using Gene.Evolution;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // GDD 4.4: 30 biomass = +1 heart, at most 2 hearts per region (v5: none), the rest of the bar stays full.
    public class EconomyTests
    {
        private EventBus _bus;
        private EvolutionService _evolution;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _evolution = new EvolutionService(_bus, new SaveData { ChapterId = "ch1", MaxHealth = 5 }, null, EconomyTestData.Rules());
        }

        [Test]
        public void ThirtyBiomass_GivesOneHeart_RemainderKept_EventRaised()
        {
            var newMax = 0;
            _bus.Subscribe<HeartGained>(e => newMax = e.NewMax);

            Assert.AreEqual(0, _evolution.AddBiomass(29, "v1"));
            Assert.AreEqual(1, _evolution.AddBiomass(6, "v1"));

            Assert.AreEqual(6, _evolution.MaxHealth);
            Assert.AreEqual(5, _evolution.Biomass);
            Assert.AreEqual(6, newMax);
        }

        [Test]
        public void RegionCap_StopsAtTwoHearts_BarStaysFullAtThirty()
        {
            Assert.AreEqual(2, _evolution.AddBiomass(100, "v1")); // 100 = 3 hearts' worth, only 2 allowed
            Assert.AreEqual(7, _evolution.MaxHealth);
            Assert.AreEqual(30, _evolution.Biomass, "stuck at a full bar");
            Assert.IsTrue(_evolution.IsRegionCapped("v1"));

            Assert.AreEqual(0, _evolution.AddBiomass(10, "v1"));
            Assert.AreEqual(7, _evolution.MaxHealth);
            Assert.AreEqual(30, _evolution.Biomass);
        }

        [Test]
        public void RegionWithNoExtraHearts_NeverGivesAny()
        {
            Assert.IsTrue(_evolution.IsRegionCapped("v5"));
            Assert.AreEqual(0, _evolution.AddBiomass(50, "v5"));
            Assert.AreEqual(5, _evolution.MaxHealth);
            Assert.AreEqual(30, _evolution.Biomass);
        }

        [Test]
        public void UnknownRegion_IsTreatedAsCapped()
        {
            Assert.AreEqual(0, _evolution.AddBiomass(30, "nowhere"));
            Assert.AreEqual(0, _evolution.AddBiomass(30, null));
            Assert.AreEqual(5, _evolution.MaxHealth);
        }

        [Test]
        public void RegionsAreCountedSeparately_AndSavedAsIds()
        {
            _evolution.AddBiomass(100, "v1");
            Assert.IsFalse(_evolution.IsRegionCapped("v2"));

            Assert.AreEqual(1, _evolution.AddBiomass(1, "v2")); // the full bar carried over buys v2's first heart
            Assert.AreEqual(8, _evolution.MaxHealth);
            Assert.AreEqual(1, _evolution.Biomass);
            CollectionAssert.AreEquivalent(new[] { "v1:2", "v2:1" }, _evolution.Data.RegionHearts);
        }

        [Test]
        public void AddDna_AddsAndRaises()
        {
            var raised = 0;
            _bus.Subscribe<DnaChanged>(e => raised++);

            _evolution.AddDna(3);
            _evolution.AddDna(0);

            Assert.AreEqual(3, _evolution.Dna);
            Assert.AreEqual(1, raised);
        }
    }
}
