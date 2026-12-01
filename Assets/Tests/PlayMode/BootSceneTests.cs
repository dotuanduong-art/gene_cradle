using System.Collections;
using Gene.Core;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    public class BootSceneTests
    {
        [SetUp]
        public void SetUp() => Services.Clear();

        [UnityTest]
        public IEnumerator LoadingBoot_RegistersEventBus()
        {
            SceneManager.LoadScene("Boot");
            yield return null;

            Assert.IsNotNull(Services.Get<EventBus>());
        }
    }
}
