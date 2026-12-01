using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Gene.Tests.EditMode
{
    // Art Bible §5: a layer with factor f appears to move f times as fast as the gameplay layer.
    public class ParallaxTests
    {
        private static readonly Vector2 Delta = new(10f, -5f);

        [Test] public void FactorOneStaysWithTheWorld() => Assert.AreEqual(Vector2.zero, ParallaxLayer.Offset(Delta, 1f));

        [Test] public void FarLayerFollowsTheCameraMostly() => Assert.That(ParallaxLayer.Offset(Delta, 0.2f), Is.EqualTo(Delta * 0.8f).Using(Vector2EqualityComparer.Instance));

        [Test] public void ForegroundMovesAgainstTheCamera() => Assert.That(ParallaxLayer.Offset(Delta, 1.2f), Is.EqualTo(Delta * -0.2f).Using(Vector2EqualityComparer.Instance));
    }
}
