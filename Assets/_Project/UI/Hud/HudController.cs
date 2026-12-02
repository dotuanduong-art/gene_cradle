using System.Collections.Generic;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// The in-game HUD (UIUX section 2). Not a router screen: it never pauses or takes input. Layout in Hud.uxml / Hud.uss; this class fills it.
    /// Health, biomass, DNA and the ability slot fade after HoldSeconds without change; the oxygen ring, boss bar and shell arrow only exist
    /// while relevant, so they never fade. The oxygen ring is a UI Toolkit element placed over the player (no world-space renderer).
    /// Values are polled each frame (cheap, and survives Health.Init on respawn); biomass flashes on HeartGained.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class HudController : MonoBehaviour
    {
        private const float HoldSeconds = 4f;      // UIUX section 2
        private const float FadeSeconds = 0.5f;    // AI-chot
        private const float MinAlpha = 0.25f;      // AI-chot
        private const float OxygenDanger = 0.3f;   // UIUX section 2
        private const float RingDiameter = 34f;    // UI px around the player sprite
        private const float ArrowMargin = 8f;
        private const long PulseMs = 400, BumpMs = 150, FlashMs = 250;
        private static readonly Color Interactable = new(0.561f, 0.890f, 1f);
        private static readonly Color Danger = new(0.851f, 0.263f, 0.294f);

        [SerializeField] private Camera _camera;
        [SerializeField] private PlayerOxygen _oxygen;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private Texture2D _heartIcon, _dnaIcon, _lockIcon, _arrowIcon, _abilityIcon;

        private readonly HudFade _fade = new(HoldSeconds, FadeSeconds, MinAlpha);
        private readonly List<VisualElement> _blocks = new();
        private readonly List<Boss> _bosses = new();
        private GameSession _session;
        private EvolutionService _evolution;
        private EventBus _bus;
        private string _region, _roomId;
        private int _lastCurrent = -1, _lastMax = -1, _lastBiomass = -1, _lastDna = -1, _lastAbilities = -1;
        private bool _lastCapped, _pulseOn;

        private VisualElement _hud, _stats, _hearts, _bioFill, _bioLock, _bioBar, _ability, _bossBar, _bossFill, _bossTicks, _arrow;
        private Label _dnaCount;
        private RingElement _ring;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _hud = root.Q("hud");
            _stats = root.Q("stats");
            _hearts = root.Q("hearts");
            _bioBar = root.Q("bio-bar");
            _bioFill = root.Q("bio-fill");
            _bioLock = root.Q("bio-lock");
            _dnaCount = root.Q<Label>("dna-count");
            _ability = root.Q("ability-slot");
            _bossBar = root.Q("boss-bar");
            _bossFill = root.Q("boss-fill");
            _bossTicks = root.Q("boss-ticks");
            _arrow = root.Q("shell-arrow");
            Icon(root.Q("dna-icon"), _dnaIcon);
            Icon(_bioLock, _lockIcon);
            Icon(_arrow, _arrowIcon);
            Icon(_ability, _abilityIcon);
            _ring = new RingElement();
            _ring.style.position = Position.Absolute;
            _ring.style.width = RingDiameter;
            _ring.style.height = RingDiameter;
            _ring.style.display = DisplayStyle.None;
            _hud.Add(_ring);
            _hud.style.display = DisplayStyle.None;
            _hearts.schedule.Execute(Pulse).Every(PulseMs);
        }

        private void Start()
        {
            _session = Services.Get<GameSession>();
            _evolution = Services.Get<EvolutionService>();
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<RoomEntered>(OnRoomEntered);
            _bus.Subscribe<HeartGained>(OnHeartGained);
            _bus.Subscribe<BossEngaged>(OnBossEngaged);
        }

        private void OnDestroy()
        {
            if (_bus == null) return;
            _bus.Unsubscribe<RoomEntered>(OnRoomEntered);
            _bus.Unsubscribe<HeartGained>(OnHeartGained);
            _bus.Unsubscribe<BossEngaged>(OnBossEngaged);
        }

        private static void Icon(VisualElement e, Texture2D texture)
        {
            if (texture) e.style.backgroundImage = new StyleBackground(texture);
        }

        private void OnRoomEntered(RoomEntered e)
        {
            _region = e.Region;
            _roomId = e.RoomId;
        }

        private void OnHeartGained(HeartGained e) => Blip(_bioBar, "flash", FlashMs);

        private void OnBossEngaged(BossEngaged e)
        {
            if (!_bosses.Contains(e.Boss)) _bosses.Add(e.Boss);
            _bossTicks.Clear();
            foreach (var t in e.Boss.PhaseThresholds())
            {
                var tick = new VisualElement { pickingMode = PickingMode.Ignore };
                tick.AddToClassList("hud-boss-tick");
                tick.style.left = Length.Percent(t * 100f);
                _bossTicks.Add(tick);
            }
        }

        private void Update()
        {
            var playing = _session.IsPlaying && _playerHealth.Model != null;
            _hud.style.display = playing ? DisplayStyle.Flex : DisplayStyle.None;
            if (!playing) return;

            RefreshHealth(_playerHealth.Current, _playerHealth.Max);
            RefreshBiomass();
            RefreshDna();
            RefreshAbility();
            if (_playerHealth.Current <= 1) _fade.Touch(); // a last heart keeps the HUD up
            _fade.Tick(Time.unscaledDeltaTime);
            _stats.style.opacity = _fade.Alpha;

            RefreshOxygen();
            RefreshBoss();
            RefreshShellArrow();
        }

        private void RefreshHealth(int current, int max)
        {
            if (current == _lastCurrent && max == _lastMax) return;
            _lastCurrent = current;
            _lastMax = max;
            _fade.Touch();
            while (_blocks.Count < max) AddBlock();
            while (_blocks.Count > max)
            {
                _blocks[^1].RemoveFromHierarchy();
                _blocks.RemoveAt(_blocks.Count - 1);
            }
            for (var i = 0; i < _blocks.Count; i++) _blocks[i].EnableInClassList("empty", i >= current); // USS transition = break animation
        }

        private void AddBlock()
        {
            var block = new VisualElement { pickingMode = PickingMode.Ignore };
            block.AddToClassList("hud-block");
            Icon(block, _heartIcon);
            _hearts.Add(block);
            _blocks.Add(block);
        }

        // With one block left it beats like a heart.
        private void Pulse()
        {
            _pulseOn = !_pulseOn;
            for (var i = 0; i < _blocks.Count; i++)
                _blocks[i].EnableInClassList("pulse", _pulseOn && _lastCurrent == 1 && i == 0);
        }

        private void RefreshBiomass()
        {
            var capped = _region != null && _evolution.IsRegionCapped(_region);
            if (_evolution.Biomass != _lastBiomass || capped != _lastCapped) _fade.Touch();
            _lastBiomass = _evolution.Biomass;
            _lastCapped = capped;
            _bioFill.style.width = Length.Percent(HudMath.Fraction(_evolution.Biomass, _evolution.Rules.BiomassPerHeart) * 100f);
            _bioBar.EnableInClassList("capped", capped);
            _bioLock.style.display = capped ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void RefreshDna()
        {
            if (_evolution.Dna == _lastDna) return;
            if (_lastDna >= 0 && _evolution.Dna > _lastDna) Blip(_dnaCount, "bump", BumpMs);
            _lastDna = _evolution.Dna;
            _dnaCount.text = _lastDna.ToString();
            _fade.Touch();
        }

        // Chapter 1 has no active abilities with cooldowns, so this slot shows an icon only, no cooldown ring.
        private void RefreshAbility()
        {
            var count = _evolution.Abilities.Count;
            if (count != _lastAbilities) _fade.Touch();
            _lastAbilities = count;
            _ability.style.display = count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void RefreshOxygen()
        {
            var show = _oxygen && _camera && _oxygen.InHypoxia && _hud.panel != null;
            _ring.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            if (!show) return;
            var fraction = _oxygen.Model.Fraction;
            var p = RuntimePanelUtils.CameraTransformWorldToPanel(_hud.panel, _oxygen.transform.position, _camera);
            _ring.style.left = p.x - RingDiameter * 0.5f;
            _ring.style.top = p.y - RingDiameter * 0.5f;
            _ring.Set(fraction, fraction < OxygenDanger ? Danger : Interactable);
        }

        private void RefreshBoss()
        {
            _bosses.RemoveAll(b => !b);
            float current = 0f, max = 0f;
            foreach (var b in _bosses)
            {
                current += b.Vitals.Current;
                max += b.Vitals.Max;
            }
            if (current <= 0f) _bosses.Clear();
            _bossBar.style.display = current > 0f ? DisplayStyle.Flex : DisplayStyle.None;
            _bossFill.style.width = Length.Percent(HudMath.Fraction(current, max) * 100f);
        }

        private void RefreshShellArrow()
        {
            var data = _session.Data;
            var size = _hud.layout.size;
            var show = _camera && data.HasShell && data.Shell.Room == _roomId && size.x > 0f;
            if (show)
            {
                var vp = _camera.WorldToViewportPoint(data.Shell.Position);
                show = vp.z > 0f && HudMath.IsOffscreen(vp);
                if (show)
                {
                    var at = HudMath.EdgeArrow(vp, size, ArrowMargin, out var angle);
                    _arrow.style.left = at.x - 4f; // the arrow is 8x8
                    _arrow.style.top = at.y - 4f;
                    _arrow.style.rotate = new Rotate(Angle.Degrees(angle));
                }
            }
            _arrow.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static void Blip(VisualElement e, string cls, long ms)
        {
            e.AddToClassList(cls);
            e.schedule.Execute(() => e.RemoveFromClassList(cls)).StartingIn(ms);
        }
    }
}
