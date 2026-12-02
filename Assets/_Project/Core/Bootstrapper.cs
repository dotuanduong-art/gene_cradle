using UnityEngine;

namespace Gene.Core
{
    /// <summary>Lives in the Boot scene; registers the global services that exist.</summary>
    [DefaultExecutionOrder(-1000)] // before anything that reads Services in Awake
    public sealed class Bootstrapper : MonoBehaviour
    {
        private void Awake()
        {
            Services.Register(new EventBus());
            Services.Register(new GamePause());
        }
    }
}
