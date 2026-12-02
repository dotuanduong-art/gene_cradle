using System;
using System.Collections.Generic;
using Gene.Core;
using Gene.UI;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // UI-1: router stack (which screen is visible) and the counted pause.
    public class ScreenStackTests
    {
        private sealed class Fake : IScreenView
        {
            private readonly List<string> _log;
            public Fake(ScreenId id, bool pauses, List<string> log) { Id = id; Pauses = pauses; _log = log; }
            public ScreenId Id { get; }
            public bool Pauses { get; }
            public void Show() => _log.Add("show " + Id);
            public void Hide() => _log.Add("hide " + Id);
        }

        private GamePause _pause;
        private ScreenStack _stack;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _pause = new GamePause();
            _stack = new ScreenStack(_pause);
            _log = new List<string>();
            _stack.Register(new Fake(ScreenId.Title, true, _log));
            _stack.Register(new Fake(ScreenId.SlotSelect, true, _log));
            _stack.Register(new Fake(ScreenId.Pause, true, _log));
            _stack.Register(new Fake(ScreenId.Map, false, _log));
        }

        [Test]
        public void Open_ShowsTopHidesBelow_CloseRestoresBelow()
        {
            _stack.Open(ScreenId.Title);
            _stack.Open(ScreenId.SlotSelect);
            _stack.Close();
            CollectionAssert.AreEqual(new[] { "show Title", "hide Title", "show SlotSelect", "hide SlotSelect", "show Title" }, _log);
            Assert.AreEqual(ScreenId.Title, _stack.Top.Id);
        }

        [Test]
        public void Pause_IsHeldWhileAnyPausingScreenIsOpen()
        {
            _stack.Open(ScreenId.Title);
            _stack.Open(ScreenId.SlotSelect);
            Assert.AreEqual(2, _pause.Count);
            _stack.Close();
            Assert.IsTrue(_pause.IsPaused);
            _stack.Close();
            Assert.IsFalse(_pause.IsPaused);
        }

        [Test]
        public void NonPausingScreen_DoesNotPause()
        {
            _stack.Open(ScreenId.Map);
            Assert.IsFalse(_pause.IsPaused);
        }

        [Test]
        public void OpenRoot_ClosesEverythingFirst_AndCloseAllReleasesThePause()
        {
            _stack.Open(ScreenId.Pause);
            _stack.Open(ScreenId.SlotSelect);
            _stack.OpenRoot(ScreenId.Title);
            Assert.AreEqual(1, _stack.Count);
            Assert.AreEqual(1, _pause.Count);
            _stack.CloseAll();
            Assert.AreEqual((0, false), (_stack.Count, _pause.IsPaused));
        }

        [Test]
        public void Open_SameScreenTwice_IsIgnored_UnregisteredThrows_CloseOnEmptyIsNoop()
        {
            _stack.Close();
            _stack.Open(ScreenId.Pause);
            _stack.Open(ScreenId.Pause);
            Assert.AreEqual((1, 1), (_stack.Count, _pause.Count));
            Assert.Throws<InvalidOperationException>(() => _stack.Open(ScreenId.Settings));
            Assert.IsFalse(_stack.IsRegistered(ScreenId.Settings));
        }

        [Test]
        public void GamePause_ResolveZeroesOnlyWhilePaused_PopWithoutPushThrows_ChangedFiresOnEdges()
        {
            var changes = 0;
            _pause.Changed += () => changes++;
            _pause.BaseScale = 0.7f;
            Assert.AreEqual(0.7f, _pause.Resolve(_pause.BaseScale));
            _pause.Push();
            _pause.Push();
            Assert.AreEqual(0f, _pause.Resolve(1f));
            _pause.Pop();
            _pause.Pop();
            Assert.AreEqual(2, changes, "once going paused, once going free");
            Assert.Throws<InvalidOperationException>(() => _pause.Pop());
        }
    }
}
