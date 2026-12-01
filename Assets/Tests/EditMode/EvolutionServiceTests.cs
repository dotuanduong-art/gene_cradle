using Gene.Core;
using Gene.Evolution;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class EvolutionServiceTests
    {
        [Test]
        public void UnlockAbility_HasIt_RaisesOnce()
        {
            var bus = new EventBus();
            var raised = 0;
            bus.Subscribe<AbilityUnlocked>(e => { Assert.AreEqual("burrow", e.Id); raised++; });
            var evolution = new EvolutionService(bus, new SaveData(), null, EconomyTestData.Rules());

            Assert.IsFalse(evolution.HasAbility("burrow"));
            evolution.UnlockAbility("burrow");
            evolution.UnlockAbility("burrow");

            Assert.IsTrue(evolution.HasAbility("burrow"));
            Assert.AreEqual(1, raised);
            CollectionAssert.AreEquivalent(new[] { "burrow" }, evolution.Abilities);
        }
    }
}
