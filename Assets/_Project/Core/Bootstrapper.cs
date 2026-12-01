using UnityEngine;

namespace Gene.Core
{
    /// <summary>Lives in the Boot scene; registers the global services that exist.</summary>
    public sealed class Bootstrapper : MonoBehaviour
    {
        private void Awake() => Services.Register(new EventBus());
    }
}
