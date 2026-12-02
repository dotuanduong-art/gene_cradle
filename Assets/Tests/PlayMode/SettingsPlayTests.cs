using System.Collections;
using System.IO;
using Gene.Combat;
using Gene.Core;
using Gene.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Gene.Tests.PlayMode
{
    // UI-4: needs Boot.unity built with Gene/Build UI (SettingsService + SettingsScreen) and UI strings imported.
    public class SettingsPlayTests
    {
        private SettingsService _settings;
        private UIRouter _router;
        private GamePause _pause;
        private string _dir;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _router = Services.Get<UIRouter>();
            _pause = Services.Get<GamePause>();
            _settings = Services.Get<SettingsService>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneSettingsPlay_" + System.Guid.NewGuid().ToString("N"));
            _settings.Path = Path.Combine(_dir, "settings.json"); // never touch the real settings file
            _settings.Reload();
        }

        [TearDown]
        public void Cleanup()
        {
            _settings.SetLanguage("vi"); // the project's default locale
            _settings.Data.SlowGame = false;
            _settings.Apply();
            Time.timeScale = 1f;
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [UnityTest]
        public IEnumerator ChangingLanguage_UpdatesTheTitleLabel()
        {
            _router.Open(ScreenId.Settings);
            var label = _router.Top.GetComponent<UIDocument>().rootVisualElement.Q<Label>("lbl-title");

            _settings.SetLanguage("en");
            yield return null;
            var english = label.text;
            _settings.SetLanguage("vi");
            yield return null;
            var vietnamese = label.text;

            Assert.AreEqual(Loc.Get("settings.title"), vietnamese);
            Assert.AreNotEqual(english, vietnamese);
            Assert.AreNotEqual("settings.title", english, "key missing: run Gene/Import UI Strings");
        }

        [UnityTest]
        public IEnumerator SlowGame_SurvivesHitstopAndPause()
        {
            _router.CloseAll();
            _settings.Data.SlowGame = true;
            _settings.Apply();
            var slow = _settings.Assist.SlowGameScale;
            Assert.AreEqual(slow, Time.timeScale);

            var feedback = Object.FindAnyObjectByType<HitFeedback>().Settings;
            var hitstopWas = feedback.HitstopEnabled;
            feedback.HitstopEnabled = true;
            var player = Object.FindAnyObjectByType<Gene.Player.PlayerController>().GetComponent<Health>();
            player.TakeDamage(new DamageInfo(1, Vector2.zero));
            Assert.AreEqual(0f, Time.timeScale, "hitstop did not start");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(slow, Time.timeScale, "hitstop must restore the slow base scale");

            _pause.Push();
            _pause.Apply();
            Assert.AreEqual(0f, Time.timeScale);
            _pause.Pop();
            _pause.Apply();
            Assert.AreEqual(slow, Time.timeScale, "unpausing must go back to the slow base scale, not 1");

            feedback.HitstopEnabled = hitstopWas;
        }
    }
}
