using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Gene.Tests.PlayMode
{
    /// <summary>A virtual keyboard for holding keys in PlayMode tests; Remove it in TearDown.</summary>
    public sealed class TestKeys
    {
        private readonly Keyboard _keyboard = InputSystem.AddDevice<Keyboard>();
        private readonly InputSettings.EditorInputBehaviorInPlayMode _editorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        private readonly InputSettings.BackgroundBehavior _background = InputSystem.settings.backgroundBehavior;

        // By default keyboards only reach Play Mode while the Game view has focus, and are disabled while the Editor is not the
        // foreground app; a test run usually has neither (headless, or another window in front).
        public TestKeys()
        {
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        }

        public void Hold(params Key[] keys)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        /// <summary>Queues the key state for the next frame's input update, so WasPressedThisFrame sees it in that frame's Update.</summary>
        public void Queue(params Key[] keys) => InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));

        public void Remove()
        {
            InputSystem.RemoveDevice(_keyboard);
            InputSystem.settings.editorInputBehaviorInPlayMode = _editorBehavior;
            InputSystem.settings.backgroundBehavior = _background;
        }
    }
}
