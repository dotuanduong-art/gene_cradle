using System.Collections;
using System.IO;
using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using Gene.UI;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Gene.Tests.PlayMode
{
    // UI-2: needs Boot.unity built with Gene/Build UI (HUD included). The HUD reads game state and reacts to its events.
    public class HudPlayTests
    {
        private GameSession _session;
        private VisualElement _root;
        private string _dir;

        [UnitySetUp]
        public IEnumerator NewGame()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _session = Services.Get<GameSession>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneHudTest_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            yield return _session.StartNew(0, "Room_Test_01", "C1");
            _root = Object.FindFirstObjectByType<HudController>().GetComponent<UIDocument>().rootVisualElement;
            yield return null;
            yield return null;
        }

        [TearDown]
        public void Cleanup()
        {
            Time.timeScale = 1f;
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private static Health Player() => Object.FindFirstObjectByType<PlayerOxygen>().GetComponent<Health>();

        [UnityTest]
        public IEnumerator Hud_ShowsOneBlockPerHeart_AndBreaksOneOnDamage()
        {
            var hearts = _root.Q("hearts");
            Assert.AreEqual(DisplayStyle.Flex, _root.Q("hud").style.display.value);
            Assert.AreEqual(Player().Max, hearts.childCount);
            Assert.AreEqual(0, hearts.Query(className: "empty").ToList().Count);

            Player().TakeDamage(new DamageInfo(1, Vector2.zero));
            yield return null;
            Assert.AreEqual(1, hearts.Query(className: "empty").ToList().Count);
        }

        [UnityTest]
        public IEnumerator Hud_DnaCountFollowsDna_AndTouchRestoresFullOpacity()
        {
            Services.Get<EvolutionService>().AddDna(3);
            yield return null;
            Assert.AreEqual("3", _root.Q<Label>("dna-count").text);
            Assert.AreEqual(1f, _root.Q("stats").resolvedStyle.opacity, 1e-3f);
        }

        [UnityTest]
        public IEnumerator Hud_ShellArrowShowsOnlyForAnOffscreenShellInThisRoom()
        {
            var arrow = _root.Q("shell-arrow");
            yield return null;
            Assert.AreEqual(DisplayStyle.None, arrow.style.display.value, "no shell yet");

            _session.Data.HasShell = true;
            _session.Data.Shell = new GeneShellData { Room = "Room_Test_01", Position = new Vector2(5000f, 0f) };
            yield return null;
            Assert.AreEqual(DisplayStyle.Flex, arrow.style.display.value);

            _session.Data.Shell.Room = "Elsewhere";
            yield return null;
            Assert.AreEqual(DisplayStyle.None, arrow.style.display.value);
        }

        [UnityTest]
        public IEnumerator Hud_HiddenAfterLeavingTheSlot()
        {
            _session.EndSession();
            yield return null;
            Assert.AreEqual(DisplayStyle.None, _root.Q("hud").style.display.value);
        }
    }
}
