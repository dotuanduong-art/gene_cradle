using System.Collections;
using System.IO;
using Gene.Core;
using Gene.UI;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Gene.Tests.PlayMode
{
    // UI-1: needs Boot.unity built with Gene/Build UI. Title -> slot select -> new game; pause; chapter end; back to title.
    public class UiFlowPlayTests
    {
        private UIRouter _router;
        private GameSession _session;
        private GamePause _pause;
        private string _dir;

        [UnitySetUp]
        public IEnumerator LoadBootWithTitle()
        {
            UIRouter.OpenTitleOnStart = true;
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _router = Services.Get<UIRouter>();
            _session = Services.Get<GameSession>();
            _pause = Services.Get<GamePause>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneUiTest_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            _router.OpenRoot(ScreenId.Title); // refresh now that the save folder is the empty temp one
        }

        [TearDown]
        public void Cleanup()
        {
            UIRouter.OpenTitleOnStart = false;
            Time.timeScale = 1f;
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private Button Find(string name) => _router.Top.GetComponent<UIDocument>().rootVisualElement.Q<Button>(name);

        private void Press(string buttonName)
        {
            Find(buttonName).Focus();
            _router.Submit();
        }

        private static IEnumerator Settle() { yield return null; yield return null; } // pressed events may be queued by the panel

        private IEnumerator NewGameInSlot0()
        {
            Press("btn-new");
            yield return Settle();
            Assert.AreEqual(ScreenId.SlotSelect, _router.Top.Id);
            // Not pressing the slot: its start ids are the real chapter's, which the test map does not have.
            yield return _session.StartNew(0, "Room_Test_01", "C1");
        }

        [UnityTest]
        public IEnumerator Boot_ShowsTitle_Paused_ContinueHiddenWithoutSaves()
        {
            Assert.AreEqual(ScreenId.Title, _router.Top.Id);
            Assert.IsTrue(_pause.IsPaused);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(DisplayStyle.None, Find("btn-continue").style.display.value);
            yield break;
        }

        [UnityTest]
        public IEnumerator NewGame_ClosesMenus_ResumesTime()
        {
            yield return NewGameInSlot0();
            yield return null;
            Assert.IsNull(_router.Top);
            Assert.IsFalse(_pause.IsPaused);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator Pause_OpensAndResumes_AndBackToTitleSavesAndLeavesTheSlot()
        {
            yield return NewGameInSlot0();
            yield return null;
            _router.Open(ScreenId.Pause);
            Assert.AreEqual(0f, Time.timeScale);
            Press("btn-resume");
            yield return Settle();
            Assert.AreEqual(1f, Time.timeScale);

            _router.Open(ScreenId.Pause);
            Press("btn-title");
            yield return Settle();
            var start = Time.realtimeSinceStartup;
            while (_router.Top == null || _router.Top.Id != ScreenId.Title)
            {
                Assert.Less(Time.realtimeSinceStartup - start, 5f, "never reached the title");
                yield return null;
            }
            Assert.IsFalse(_session.IsPlaying);
            Assert.IsTrue(_session.SlotExists(0));
            Assert.IsNull(Services.Get<RoomService>().Current);
            Assert.AreNotEqual(DisplayStyle.None, Find("btn-continue").style.display.value, "a save exists now");
        }

        [UnityTest]
        public IEnumerator OverwritingAUsedSlot_AsksFirst()
        {
            yield return NewGameInSlot0();
            yield return null;
            _router.Open(ScreenId.Pause);
            Press("btn-title");
            yield return Settle();
            while (_router.Top == null || _router.Top.Id != ScreenId.Title) yield return null;

            Press("btn-new");
            yield return Settle();
            Press("btn-slot-0");
            yield return Settle();
            Assert.IsFalse(_session.IsPlaying, "waiting for the overwrite confirm");
            Assert.AreEqual(DisplayStyle.Flex, _router.Top.GetComponent<UIDocument>().rootVisualElement.Q("confirm").style.display.value);
            Press("btn-no");
            yield return Settle();
            Assert.IsFalse(_session.IsPlaying);
        }

        [UnityTest]
        public IEnumerator ChapterCompleted_OpensTheSummary()
        {
            yield return NewGameInSlot0();
            yield return null;
            _session.Data.Deaths = 3;
            Services.Get<EventBus>().Raise(new ChapterCompleted("ch1"));
            Assert.AreEqual(ScreenId.ChapterEnd, _router.Top.Id);
            Assert.AreEqual(0f, Time.timeScale);
        }
    }
}
