using System.Collections;
using System.IO;
using System.Linq;
using Gene.Core;
using Gene.Evolution;
using Gene.UI;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Gene.Tests.PlayMode
{
    // UI-3: needs Boot.unity built with Gene/Build UI. Evolution menu at a cradle (Interact, hold to buy/equip), map pins, bestiary page.
    public class UiMapMenuPlayTests
    {
        private UIRouter _router;
        private GameSession _session;
        private EvolutionService _evolution;
        private TestKeys _keys;
        private string _dir;

        [UnitySetUp]
        public IEnumerator StartGameAtCradle()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _router = Services.Get<UIRouter>();
            _session = Services.Get<GameSession>();
            _evolution = Services.Get<EvolutionService>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneMapUiTest_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            _keys = new TestKeys();
            yield return _session.StartNew(0, "Room_Test_01", "C1");
            yield return WaitUntil(() => GeneCradle.Touching != null, "the player never touched the cradle");
        }

        [TearDown]
        public void Cleanup()
        {
            _keys.Remove();
            Time.timeScale = 1f;
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private static IEnumerator WaitUntil(System.Func<bool> condition, string message)
        {
            var start = Time.realtimeSinceStartup;
            while (!condition())
            {
                Assert.Less(Time.realtimeSinceStartup - start, 5f, message);
                yield return new WaitForFixedUpdate();
            }
        }

        private VisualElement TopRoot => _router.Top.GetComponent<UIDocument>().rootVisualElement;

        private IEnumerator Tap(Key key)
        {
            _keys.Queue(key);
            yield return null;
            _keys.Queue();
            yield return null;
        }

        private IEnumerator OpenEvolution()
        {
            yield return Tap(Key.F);
            Assert.IsNotNull(_router.Top);
            Assert.AreEqual(ScreenId.Evolution, _router.Top.Id);
        }

        private IEnumerator Hold(Key key, float seconds)
        {
            _keys.Hold(key);
            yield return new WaitForSecondsRealtime(seconds);
            _keys.Hold();
            yield return null;
        }

        private IEnumerator Highlight(string traitId)
        {
            TopRoot.Q<Button>($"btn-trait-{traitId}").Focus();
            yield return null;
            yield return null;
        }

        private TraitData Trait(string id) => _session.Traits.First(t => t.Id == id);

        [UnityTest]
        public IEnumerator Interact_AtACradle_OpensTheEvolutionMenu_AndPauses()
        {
            yield return OpenEvolution();
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsNotNull(TopRoot.Q<Button>("btn-trait-mineral_shell"), "this chapter's traits are listed");
            Assert.IsNull(TopRoot.Q<Button>("btn-trait-no_such_trait"));
        }

        [UnityTest]
        public IEnumerator Interact_AwayFromTheCradle_DoesNothing()
        {
            _session.Player.GetComponent<Rigidbody2D>().position = new Vector2(500f, 500f);
            yield return WaitUntil(() => GeneCradle.Touching == null, "still touching the cradle");
            yield return Tap(Key.F);
            Assert.IsNull(_router.Top);
        }

        [UnityTest]
        public IEnumerator HoldingSubmit_BuysAndEquips_ShortTapDoesNot()
        {
            var shell = Trait("mineral_shell");
            _session.Data.Dna = shell.DnaCost + 1;
            yield return OpenEvolution();
            yield return Highlight("mineral_shell");

            yield return Hold(Key.Space, 0.3f);
            Assert.IsFalse(_evolution.Owns("mineral_shell"), "a short press must not buy");

            yield return Hold(Key.Space, 1.4f);
            Assert.IsTrue(_evolution.Owns("mineral_shell"));
            Assert.IsTrue(_evolution.IsEquipped("mineral_shell"));
            Assert.AreEqual(1, _session.Data.Dna);
        }

        [UnityTest]
        public IEnumerator NotEnoughDna_ConfirmDoesNothing()
        {
            _session.Data.Dna = 0;
            yield return OpenEvolution();
            yield return Highlight("mineral_shell");
            yield return Hold(Key.Space, 1.4f);
            Assert.IsFalse(_evolution.Owns("mineral_shell"));
            Assert.AreEqual(0, _session.Data.Dna);
        }

        [UnityTest]
        public IEnumerator OwnedTrait_EquipsForFree_ReplacingTheSlotMate()
        {
            var shell = Trait("mineral_shell");
            var soft = Trait("soft_body");
            _session.Data.Dna = shell.DnaCost + soft.DnaCost;
            _evolution.Buy(shell);
            _evolution.Buy(soft);
            _evolution.Equip(shell);
            yield return OpenEvolution();
            yield return Highlight("soft_body");
            yield return Hold(Key.Space, 1.4f);
            Assert.IsTrue(_evolution.IsEquipped("soft_body"));
            Assert.IsFalse(_evolution.IsEquipped("mineral_shell"));
            Assert.AreEqual(0, _session.Data.Dna, "equipping an owned trait costs nothing");
        }

        [UnityTest]
        public IEnumerator Map_OpensWithMapKey_PinsAreStoredInTheSave_AndItCloses()
        {
            yield return Tap(Key.Tab);
            Assert.AreEqual(ScreenId.Map, _router.Top.Id);
            Assert.AreEqual(0f, Time.timeScale);

            _router.Submit();
            Assert.AreEqual(1, _session.Data.Pins.Count);
            Assert.AreEqual("Room_Test_01", _session.Data.Pins[0].Room);

            _router.Cancel();
            Assert.IsNull(_router.Top);
            Assert.IsTrue(_session.TryPeek(0, out var saved));
            Assert.AreEqual(1, saved.Pins.Count, "closing the map saves the pins");
        }

        [UnityTest]
        public IEnumerator Bestiary_ListsSeenSpecies_DescriptionOpensWithKills()
        {
            _router.Open(ScreenId.Map);
            for (var i = 0; i < 10 && _router.Top.Id != ScreenId.Bestiary; i++) _router.Tab(1);
            Assert.AreEqual(ScreenId.Bestiary, _router.Top.Id);
            Assert.AreEqual(DisplayStyle.Flex, TopRoot.Q("empty-state").style.display.value, "nothing seen yet");

            SpeciesLog.RecordKill(_session.Data, "marrella");
            _router.Close();
            _router.Open(ScreenId.Bestiary);
            Assert.IsNotNull(TopRoot.Q<Button>("btn-species-marrella"));
            TopRoot.Q<Button>("btn-species-marrella").Focus();
            yield return null;
            yield return null;
            Assert.AreEqual(Loc.Get("bestiary.marrella.desc1"), TopRoot.Q<Label>("species-desc").text);

            for (var i = 0; i < 4; i++) SpeciesLog.RecordKill(_session.Data, "marrella");
            _router.Close();
            _router.Open(ScreenId.Bestiary);
            TopRoot.Q<Button>("btn-species-marrella").Focus();
            yield return null;
            yield return null;
            StringAssert.Contains(Loc.Get("bestiary.marrella.desc2"), TopRoot.Q<Label>("species-desc").text);
        }
    }
}
