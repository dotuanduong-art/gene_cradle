using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Lives in Boot; registers the gameplay services. Runs after Bootstrapper registered the EventBus.</summary>
    [DefaultExecutionOrder(-900)]
    public sealed class GameSession : MonoBehaviour
    {
        private void Awake() => Services.Register(new EvolutionService(Services.Get<EventBus>()));
    }
}
