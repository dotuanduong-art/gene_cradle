using System;
using Gene.Core;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Gene.Tests.EditMode
{
    public class EventBusTests
    {
        private struct Hit { public int Damage; }
        private struct Died { }

        private EventBus _bus;

        [SetUp]
        public void SetUp() => _bus = new EventBus();

        [Test]
        public void Raise_CallsSubscriberOnceWithData()
        {
            var calls = 0;
            var received = 0;
            _bus.Subscribe<Hit>(e => { calls++; received = e.Damage; });

            _bus.Raise(new Hit { Damage = 5 });

            Assert.AreEqual(1, calls);
            Assert.AreEqual(5, received);
        }

        [Test]
        public void Unsubscribe_StopsCalls()
        {
            var calls = 0;
            Action<Hit> handler = _ => calls++;
            _bus.Subscribe(handler);

            _bus.Unsubscribe(handler);
            _bus.Raise(new Hit());

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void UnsubscribeDuringRaise_DoesNotThrowOrSkipOthers()
        {
            var calls = new int[3];
            Action<Hit> first = null;
            first = _ => { calls[0]++; _bus.Unsubscribe(first); };
            _bus.Subscribe(first);
            _bus.Subscribe<Hit>(_ => calls[1]++);
            _bus.Subscribe<Hit>(_ => calls[2]++);

            Assert.DoesNotThrow(() => _bus.Raise(new Hit()));
            _bus.Raise(new Hit());

            Assert.AreEqual(new[] { 1, 2, 2 }, calls);
        }

        [Test]
        public void UnsubscribeOtherHandlerDuringRaise_ItIsNotCalled()
        {
            var laterCalls = 0;
            Action<Hit> later = _ => laterCalls++;
            _bus.Subscribe<Hit>(_ => _bus.Unsubscribe(later));
            _bus.Subscribe(later);

            _bus.Raise(new Hit());

            Assert.AreEqual(0, laterCalls);
        }

        [Test]
        public void DifferentEventTypes_DoNotMix()
        {
            var hits = 0;
            var deaths = 0;
            _bus.Subscribe<Hit>(_ => hits++);
            _bus.Subscribe<Died>(_ => deaths++);

            _bus.Raise(new Died());

            Assert.AreEqual(0, hits);
            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void Raise_WithoutSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _bus.Raise(new Hit()));
        }

        [Test]
        public void Raise_DoesNotAllocate()
        {
            _bus.Subscribe<Hit>(_ => { });
            var e = new Hit { Damage = 1 };
            _bus.Raise(e); // warm-up: first call may JIT

            Assert.That(() => _bus.Raise(e), Is.Not.AllocatingGCMemory());
        }
    }
}
