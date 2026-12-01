using System;
using System.Collections;
using Gene.Core;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.EditMode
{
    // Domain reload is disabled: entering Play twice must reset statics and re-register cleanly.
    public class BootPlayTwiceTests
    {
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";

        private sealed class Marker { }

        [UnityTest]
        public IEnumerator EnterPlayTwice_ResetsServicesAndRegistersFreshEventBus()
        {
            EditorSceneManager.OpenScene(BootPath);

            yield return new EnterPlayMode();
            var first = Services.Get<EventBus>();
            Services.Register(new Marker());
            yield return new ExitPlayMode();

            yield return new EnterPlayMode();
            var second = Services.Get<EventBus>();
            var markerSurvived = true;
            try { Services.Get<Marker>(); }
            catch (InvalidOperationException) { markerSurvived = false; }
            yield return new ExitPlayMode();

            Assert.IsFalse(markerSurvived, "Services was not reset when entering Play again.");
            Assert.IsNotNull(first);
            Assert.IsNotNull(second);
            Assert.AreNotSame(first, second);
        }
    }
}
