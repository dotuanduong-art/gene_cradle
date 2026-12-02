using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Gene.Core;
using Gene.Evolution;
using Gene.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// The evolution menu: opens with Interact while touching a gene cradle (pauses). Body in the middle, the three trait slots around it,
    /// this chapter's traits listed (focus = highlight = before/after preview). Confirm = hold Submit (or the pointer) for one second:
    /// owned trait = equip, affordable = buy and equip. Not enough DNA: still selectable, confirm dimmed, shows what is missing.
    /// Chapter 1 has no fast travel, so there is nothing to hide.
    /// </summary>
    public sealed class EvolutionScreen : UIScreen
    {
        private const float HoldSeconds = 1f; // UIUX section 3: hold 1 s to confirm
        private static readonly float[] SlotAngles = { 18f, 90f, 162f }; // pentagon corners for Weapon, Defense, Sense
        private const float SlotRadiusX = 72f, SlotRadiusY = 64f;
        private static readonly Vector2 BodyCentre = new(112f, 80f);

        private readonly HoldTimer _hold = new(HoldSeconds);
        private readonly List<TraitData> _traits = new();
        private readonly Label[] _slotNodes = new Label[3];
        private readonly Dictionary<string, Button> _rows = new();
        private GameSession _session;
        private EvolutionService _evolution;
        private VisualElement _list;
        private VisualElement _bodyImage;
        private VisualElement _stats;
        private VisualElement _fill;
        private Label _dna;
        private Label _bio;
        private Label _action;
        private Label _abilities;
        private TraitData _highlight;
        private bool _open;
        private bool _pointerHeld;

        public override ScreenId Id => ScreenId.Evolution;
        public override string OpenAction => "Interact";
        public override bool CanOpen => GeneCradle.Touching != null;

        protected override void OnBuilt()
        {
            _list = Root.Q("trait-list");
            _bodyImage = Root.Q("body-image");
            _stats = Root.Q("stat-list");
            _fill = Root.Q("hold-fill");
            _dna = Root.Q<Label>("dna");
            _bio = Root.Q<Label>("trait-bio");
            _action = Root.Q<Label>("action");
            _abilities = Root.Q<Label>("abilities");
            for (var i = 0; i < _slotNodes.Length; i++)
            {
                _slotNodes[i] = Root.Q<Label>($"slot-{i}");
                var angle = SlotAngles[i] * Mathf.Deg2Rad;
                _slotNodes[i].style.left = BodyCentre.x + SlotRadiusX * Mathf.Cos(angle) - 40f; // node is 80 wide
                _slotNodes[i].style.top = BodyCentre.y - SlotRadiusY * Mathf.Sin(angle) - 10f;
            }
            Root.RegisterCallback<PointerUpEvent>(_ => _pointerHeld = false, TrickleDown.TrickleDown);
            Root.RegisterCallback<PointerCancelEvent>(_ => _pointerHeld = false, TrickleDown.TrickleDown);
        }

        protected override void OnShow()
        {
            _session = Services.Get<GameSession>();
            _evolution = Services.Get<EvolutionService>();
            _traits.Clear();
            _traits.AddRange(_session.Traits.Where(_evolution.CanEquip));
            var sprite = _session.Player.GetComponentInChildren<SpriteRenderer>();
            _bodyImage.style.backgroundImage = sprite && sprite.sprite ? new StyleBackground(sprite.sprite) : new StyleBackground(StyleKeyword.None);
            BuildList();
            _highlight = _traits.Count > 0 ? _traits[0] : null;
            _hold.Reset();
            _pointerHeld = false;
            _open = true;
            Refresh();
        }

        protected override void OnHide()
        {
            _open = false;
            _hold.Reset();
        }

        protected override void OnLocaleChanged()
        {
            if (_open) Refresh();
        }

        private void Update()
        {
            if (!_open || _highlight == null) return;
            var action = TraitPreview.ActionFor(_evolution, _highlight);
            var held = TraitPreview.CanConfirm(action) && (Router.SubmitHeld || _pointerHeld);
            if (_hold.Tick(held, Time.unscaledDeltaTime)) Confirm(action);
            _fill.style.width = Length.Percent(_hold.Progress * 100f);
        }

        // Holding is read in Update; the router's Submit press has nothing more to do here.
        public override void Submit() { }

        private void Confirm(TraitAction action)
        {
            if (action == TraitAction.Buy && !_evolution.Buy(_highlight)) return;
            if (!_evolution.Equip(_highlight)) return;
            _session.Save();
            Refresh();
        }

        private void BuildList()
        {
            _list.Clear();
            _rows.Clear();
            foreach (var trait in _traits)
            {
                var shown = trait;
                var button = new Button { name = $"btn-trait-{trait.Id}" };
                button.AddToClassList("btn");
                button.AddToClassList("evo-trait");
                button.RegisterCallback<FocusInEvent>(_ => Highlight(shown));
                button.RegisterCallback<PointerDownEvent>(_ => _pointerHeld = true);
                _list.Add(button);
                _rows[trait.Id] = button;
            }
        }

        private void Highlight(TraitData trait)
        {
            if (trait == _highlight) return;
            _highlight = trait;
            _hold.Reset();
            ShowDetail();
        }

        private void Refresh()
        {
            _dna.text = Loc.Fmt("evo.dna", _evolution.Dna);
            foreach (var trait in _traits)
            {
                var name = Loc.Get($"trait.{trait.Id}.name");
                _rows[trait.Id].text = _evolution.IsEquipped(trait.Id) ? Loc.Fmt("evo.row.equipped", name)
                    : _evolution.Owns(trait.Id) ? Loc.Fmt("evo.row.owned", name)
                    : Loc.Fmt("evo.row.cost", name, trait.DnaCost);
            }
            for (var i = 0; i < _slotNodes.Length; i++)
            {
                var equipped = _traits.FirstOrDefault(t => (int)t.Slot == i && _evolution.IsEquipped(t.Id));
                var traitName = equipped ? Loc.Get($"trait.{equipped.Id}.name") : Loc.Get("evo.slot.empty");
                _slotNodes[i].text = Loc.Fmt("evo.slot", Loc.Get($"evo.slot.{(TraitSlot)i}"), traitName);
            }
            var abilities = _evolution.Abilities.Select(id => Loc.Get($"ability.{id}.name")).ToList();
            _abilities.text = Loc.Fmt("evo.abilities", abilities.Count == 0 ? Loc.Get("evo.abilities.none") : string.Join(", ", abilities));
            ShowDetail();
        }

        private void ShowDetail()
        {
            _stats.Clear();
            if (_highlight == null)
            {
                _bio.text = string.Empty;
                _action.text = string.Empty;
                return;
            }
            _bio.text = Loc.Get($"evo.trait.{_highlight.Id}.bio");
            var changes = TraitPreview.Changes(_evolution.Stats, _evolution.StatsIf(_highlight), _session.Player.Profile.BiteDamage);
            if (changes.Count == 0) AddStat(Loc.Get("evo.stat.none"), null);
            foreach (var c in changes) AddStat(Loc.Fmt($"evo.stat.{c.Key}", Num(c.Before), Num(c.After)), c.Better);

            var action = TraitPreview.ActionFor(_evolution, _highlight);
            _action.text = action switch
            {
                TraitAction.Equipped => Loc.Get("evo.action.equipped"),
                TraitAction.Equip => Loc.Get("evo.action.equip"),
                TraitAction.Buy => Loc.Fmt("evo.action.buy", _highlight.DnaCost),
                _ => Loc.Fmt("evo.action.needdna", _highlight.DnaCost - _evolution.Dna),
            };
            _action.EnableInClassList("dim", !TraitPreview.CanConfirm(action));
        }

        private void AddStat(string text, bool? better)
        {
            var label = new Label(text);
            label.AddToClassList(better == null ? "text-small" : better.Value ? "stat-better" : "stat-worse");
            _stats.Add(label);
        }

        private static string Num(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
