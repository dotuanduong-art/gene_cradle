using Gene.Core;
using Gene.Evolution;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gene.World
{
    /// <summary>
    /// On the Player: sets the global 2D light to the room's ambient, dims it inside a DarkZone, and sizes the light around the player:
    /// in the dark, Mắt kép sight (its Power, D32) or bare sight; Đốm phát sáng glows everywhere.
    /// </summary>
    public sealed class PlayerVision : MonoBehaviour
    {
        [SerializeField] private WorldRules _rules;
        [SerializeField] private AbilityData _eye;
        [SerializeField] private Light2D _playerLight;
        [SerializeField] private Light2D _globalLight;

        private float _darkUntil = float.NegativeInfinity;
        private Color _ambient = Color.white;
        private EvolutionService _evolution;
        private EventBus _bus;

        public bool InDark => Time.fixedTime <= _darkUntil;
        public float SightRadius { get; private set; }

        /// <summary>Called by DarkZone every physics step it touches the player.</summary>
        public void MarkDark() => _darkUntil = Time.fixedTime + Time.fixedDeltaTime;

        private void Start()
        {
            _evolution = Services.Get<EvolutionService>();
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<RoomEntered>(OnRoomEntered);
        }

        private void OnDestroy() => _bus?.Unsubscribe<RoomEntered>(OnRoomEntered);

        private void OnRoomEntered(RoomEntered e) => _ambient = Services.Get<RoomService>().Current.Ambient;

        private void LateUpdate()
        {
            var dark = InDark;
            _globalLight.color = _ambient;
            _globalLight.intensity = dark ? _rules.DarkAmbient : 1f;

            var sight = !dark ? 0f : _evolution.HasAbility(_eye.Id) ? _eye.Power : _rules.DarkVision;
            SightRadius = Mathf.Max(sight, _evolution.Stats.LightRadius);
            _playerLight.enabled = SightRadius > 0f;
            _playerLight.pointLightOuterRadius = SightRadius;
        }
    }
}
