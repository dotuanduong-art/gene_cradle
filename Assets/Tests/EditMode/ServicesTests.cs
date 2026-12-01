using System;
using Gene.Core;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class ServicesTests
    {
        [SetUp]
        public void SetUp() => Services.Clear();

        [TearDown]
        public void TearDown() => Services.Clear();

        [Test]
        public void Get_ReturnsRegisteredInstance()
        {
            var bus = new EventBus();
            Services.Register(bus);

            Assert.AreSame(bus, Services.Get<EventBus>());
        }

        [Test]
        public void Get_Unregistered_ThrowsWithTypeName()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => Services.Get<EventBus>());
            StringAssert.Contains(nameof(EventBus), ex.Message);
        }
    }
}
