using Gene.Combat;
using Gene.Core;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // D47: Health.Blocks stops a hit completely (shells, curled trilobites, spines).
    public class HealthBlocksTests
    {
        private GameObject _go;
        private Health _health;
        private EventBus _bus;
        private int _damaged, _blocked;

        [SetUp]
        public void SetUp()
        {
            Services.Clear();
            _bus = new EventBus();
            Services.Register(_bus);
            _bus.Subscribe<Damaged>(_ => _damaged++);
            _bus.Subscribe<Blocked>(_ => _blocked++);
            _damaged = _blocked = 0;
            _go = new GameObject("Health", typeof(Rigidbody2D));
            _health = _go.AddComponent<Health>();
            _health.Init(10, 0f, 5f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
            Services.Clear();
        }

        [Test]
        public void BlockedHit_NoDamage_NoPush_NoDamagedEvent_RaisesBlocked()
        {
            _health.Blocks = info => info.Direction.y > 0f;

            _health.TakeDamage(new DamageInfo(4, Vector2.up));

            Assert.AreEqual(10, _health.Current);
            Assert.AreEqual(Vector2.zero, _go.GetComponent<Rigidbody2D>().linearVelocity);
            Assert.AreEqual(0, _damaged);
            Assert.AreEqual(1, _blocked);
        }

        [Test]
        public void HitThePredicateLetsThrough_StillDamages()
        {
            _health.Blocks = info => info.Direction.y > 0f;

            _health.TakeDamage(new DamageInfo(4, Vector2.down));

            Assert.AreEqual(6, _health.Current);
            Assert.AreEqual(1, _damaged);
            Assert.AreEqual(0, _blocked);
        }

        [Test]
        public void NoPredicate_DamagesAsBefore()
        {
            _health.TakeDamage(new DamageInfo(4, Vector2.up));

            Assert.AreEqual(6, _health.Current);
            Assert.AreEqual(0, _blocked);
        }
    }
}
