using System.Collections.Generic;
using Gene.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// Settings (UIUX section 4): five groups (Q/E or tab keys switch), each a list of "label: value" rows.
    /// Up/down move between rows, left/right change the value, Submit changes it too (or starts a rebind, or resets keys).
    /// The values and what they do live in <see cref="SettingsRows"/> and <see cref="SettingsService"/>.
    /// </summary>
    public sealed class SettingsScreen : UIScreen
    {
        private readonly Dictionary<Button, SettingRow> _rowOf = new();
        private List<SettingRow>[] _groups;
        private VisualElement[] _containers;
        private ScrollView _scroll;
        private Label _groupLabel;
        private int _group;

        public override ScreenId Id => ScreenId.Settings;

        protected override void OnBuilt()
        {
            _scroll = Root.Q<ScrollView>("rows");
            _groupLabel = Root.Q<Label>("lbl-group");
            Root.Q<Button>("btn-back").clicked += Router.Close;

            _rowOf.Clear();
            _scroll.contentContainer.Clear();
            _groups = SettingsRows.Build(Services.Get<SettingsService>(), RefreshAll);
            _containers = new VisualElement[_groups.Length];
            for (var g = 0; g < _groups.Length; g++)
            {
                _containers[g] = new VisualElement();
                _scroll.Add(_containers[g]);
                foreach (var row in _groups[g])
                {
                    var r = row;
                    r.Button = new Button { name = "row-" + r.LabelKey };
                    r.Button.AddToClassList("setting");
                    r.Button.clicked += () => { Change(r, 1); };
                    _containers[g].Add(r.Button);
                    _rowOf[r.Button] = r;
                }
            }
            SelectGroup(_group);
        }

        protected override void OnShow() => RefreshAll();
        protected override void OnLocaleChanged() => RefreshAll();

        public override void Tab(int direction)
        {
            SelectGroup((_group + direction + _groups.Length) % _groups.Length);
            FocusFirst();
        }

        public override void Navigate(Vector2Int step)
        {
            if (step.x != 0 && CurrentFocus() is Button b && _rowOf.TryGetValue(b, out var row) && row.Adjust != null)
            {
                Change(row, step.x);
                return;
            }
            base.Navigate(step);
            if (CurrentFocus() != null) _scroll.ScrollTo(CurrentFocus());
        }

        private static void Change(SettingRow row, int direction)
        {
            if (row.Activate != null) row.Activate();
            else row.Adjust(direction);
            row.Refresh();
        }

        private void SelectGroup(int group)
        {
            _group = group;
            for (var g = 0; g < _containers.Length; g++)
                _containers[g].style.display = g == group ? DisplayStyle.Flex : DisplayStyle.None;
            _scroll.scrollOffset = Vector2.zero;
            RefreshAll();
        }

        private void RefreshAll()
        {
            if (_groups == null) return;
            _groupLabel.text = $"< {Loc.Get(SettingsRows.GroupKeys[_group])} >";
            foreach (var rows in _groups)
                foreach (var row in rows) row.Refresh();
        }
    }
}
