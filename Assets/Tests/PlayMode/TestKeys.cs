using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Gene.Tests.PlayMode
{
    /// <summary>A virtual keyboard for holding keys in PlayMode tests; Remove it in TearDown.</summary>
    public sealed class TestKeys
    {
        private readonly Keyboard _keyboard = InputSystem.AddDevice<Keyboard>();

        public void Hold(params Key[] keys)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        /// <summary>Queues the key state for the next frame's input update, so WasPressedThisFrame sees it in that frame's Update.</summary>
        public void Queue(params Key[] keys) => InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));

        public void Remove() => InputSystem.RemoveDevice(_keyboard);
    }
}
