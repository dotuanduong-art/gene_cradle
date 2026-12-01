using Gene.Combat;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class HealthModelTests
    {
        [Test]
        public void TakeDamage_SubtractsAmount()
        {
            var h = new HealthModel(15, 0f);
            Assert.AreEqual(HitResult.Damaged, h.TakeDamage(5, 0f));
            Assert.AreEqual(10, h.Current);
        }

        [Test]
        public void WhileInvulnerable_IgnoresDamage_ThenTakesItAgain()
        {
            var h = new HealthModel(5, 1f);
            h.TakeDamage(1, 10f);
            Assert.IsTrue(h.IsInvulnerable(10.5f));
            Assert.AreEqual(HitResult.Ignored, h.TakeDamage(1, 10.99f));
            Assert.AreEqual(4, h.Current);

            Assert.IsFalse(h.IsInvulnerable(11f));
            Assert.AreEqual(HitResult.Damaged, h.TakeDamage(1, 11f));
            Assert.AreEqual(3, h.Current);
        }

        [Test]
        public void Armor_ReducesDamage_ButNeverBelowOne()
        {
            var h = new HealthModel(20, 0f) { Armor = 1 };
            h.TakeDamage(5, 0f);
            Assert.AreEqual(16, h.Current);
            h.TakeDamage(1, 1f);
            Assert.AreEqual(15, h.Current, "armor cannot cancel a hit");
        }

        [Test]
        public void ReachingZero_KillsExactlyOnce()
        {
            var h = new HealthModel(5, 0f);
            Assert.AreEqual(HitResult.Killed, h.TakeDamage(7, 0f));
            Assert.AreEqual(0, h.Current, "no negative health");
            Assert.IsTrue(h.IsDead);
            Assert.AreEqual(HitResult.Ignored, h.TakeDamage(5, 1f), "dead does not die again");
        }

        [Test]
        public void GrantInvulnerability_IgnoresHits_NeverShortens()
        {
            var h = new HealthModel(5, 1f);
            h.GrantInvulnerability(2f);
            Assert.AreEqual(HitResult.Ignored, h.TakeDamage(1, 1.9f));

            h.TakeDamage(1, 2f); // invulnerable until 3
            h.GrantInvulnerability(2.5f);
            Assert.AreEqual(3f, h.InvulnerableUntil);
        }

        [Test]
        public void RaiseMax_AddsAFilledCell()
        {
            var h = new HealthModel(5, 0f);
            h.TakeDamage(2, 0f);

            h.RaiseMax(1);

            Assert.AreEqual(6, h.Max);
            Assert.AreEqual(4, h.Current, "keeps the missing hearts, the new one comes full");
        }

        [Test]
        public void RaiseMax_WhenDead_DoesNotRevive()
        {
            var h = new HealthModel(5, 0f);
            h.TakeDamage(9, 0f);

            h.RaiseMax(1);

            Assert.AreEqual(6, h.Max);
            Assert.IsTrue(h.IsDead);
        }
    }
}
