using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Proves the PlayMode test assembly compiles and runs; replace once real PlayMode tests exist.
    public class PlayModeSmokeTest
    {
        [UnityTest]
        public IEnumerator FrameAdvances()
        {
            var start = UnityEngine.Time.frameCount;
            yield return null;
            Assert.Greater(UnityEngine.Time.frameCount, start);
        }
    }
}
