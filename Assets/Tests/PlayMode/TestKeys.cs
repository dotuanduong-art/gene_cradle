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

        public void Remove() => InputSystem.RemoveDevice(_keyboard);
    }
}
