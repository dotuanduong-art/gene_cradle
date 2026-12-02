using System.Linq;
using Gene.Core;
using Gene.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// New game: three slots with chapter, play time, % explored and body form. An empty slot starts at once;
    /// a used one asks to confirm the overwrite first. Starting a game makes the router close every menu.
    /// </summary>
    public sealed class SlotSelectScreen : UIScreen
    {
        // Where a new game wakes: scene/cradle ids are geometry, set by Gene/Build UI.
        [SerializeField] private string _startRoom;
        [SerializeField] private string _startCradle;

        private readonly Button[] _slots = new Button[SaveStore.SlotCount];
        private VisualElement _list;
        private VisualElement _confirm;
        private int _pending = -1;

        public override ScreenId Id => ScreenId.SlotSelect;

        protected override void OnBuilt()
        {
            _list = Root.Q("slot-list");
            _confirm = Root.Q("confirm");
            for (var i = 0; i < _slots.Length; i++)
            {
                var slot = i;
                _slots[i] = Root.Q<Button>($"btn-slot-{i}");
                _slots[i].clicked += () => Choose(slot);
            }
            Root.Q<Button>("btn-back").clicked += Router.Close;
            Root.Q<Button>("btn-yes").clicked += () => StartGame(_pending);
            Root.Q<Button>("btn-no").clicked += CloseConfirm;
        }

        protected override void OnShow()
        {
            CloseConfirm();
            Refresh();
            FocusFirst();
        }

        protected override void OnLocaleChanged() => Refresh();

        public override void Cancel()
        {
            if (_pending >= 0) CloseConfirm();
            else Router.Close();
        }

        private void Choose(int slot)
        {
            if (!Services.Get<GameSession>().SlotExists(slot)) { StartGame(slot); return; }
            _pending = slot;
            _list.style.display = DisplayStyle.None;
            _confirm.style.display = DisplayStyle.Flex;
            FocusFirst();
        }

        private void CloseConfirm()
        {
            var slot = _pending;
            _pending = -1;
            _confirm.style.display = DisplayStyle.None;
            _list.style.display = DisplayStyle.Flex;
            if (slot >= 0) _slots[slot].Focus();
        }

        private void StartGame(int slot) => Services.Get<GameSession>().StartNew(slot, _startRoom, _startCradle);

        private void Refresh()
        {
            var session = Services.Get<GameSession>();
            var rooms = Services.Get<RoomService>().Map;
            for (var i = 0; i < _slots.Length; i++)
            {
                _slots[i].Q<Label>("title").text = Loc.Fmt("slot.title", i + 1);
                var info1 = _slots[i].Q<Label>("info1");
                var info2 = _slots[i].Q<Label>("info2");
                if (!session.TryPeek(i, out var data))
                {
                    info1.text = Loc.Get("slot.empty");
                    info2.text = string.Empty;
                    continue;
                }
                var percent = UIFormat.Percent(data.ExploredRooms.Count, rooms ? rooms.Rooms.Count : 0);
                info1.text = Loc.Fmt("slot.stats", Loc.Get("chapter." + data.ChapterId), UIFormat.PlayTime(data.PlayTimeSeconds), percent);
                // TODO(art): show the body sprite for the equipped traits; for now their names.
                info2.text = data.EquippedTraits.Count == 0
                    ? Loc.Get("slot.noTraits")
                    : string.Join(", ", data.EquippedTraits.Select(id => Loc.Get($"trait.{id}.name")));
            }
        }
    }
}
