using System.Collections.Generic;
using System.Linq;
using Gene.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// The bestiary (second tab of the map; opened by TabRight past the last map region, TabLeft on its first tab returns).
    /// Tabs Creatures, Reliefs, Memories: chapter 1 has no relief or memory data, so those show the empty state.
    /// A creature page's description opens in three parts at 1, 5 and 10 kills (BestiaryRules).
    /// </summary>
    public sealed class BestiaryScreen : UIScreen
    {
        private const int TabCount = 3;

        [SerializeField] private BestiaryCatalog _catalog;

        private readonly VisualElement[] _tabs = new VisualElement[TabCount];
        private ScrollView _list;
        private VisualElement _pageRow;
        private VisualElement _empty;
        private VisualElement _image;
        private Label _name;
        private Label _period;
        private Label _kills;
        private Label _desc;
        private int _tab;
        private BestiaryCatalog.Entry _shown;

        public override ScreenId Id => ScreenId.Bestiary;

        protected override void OnBuilt()
        {
            for (var i = 0; i < TabCount; i++) _tabs[i] = Root.Q($"tab-{i}");
            _list = Root.Q<ScrollView>("species-list");
            _pageRow = Root.Q("page-row");
            _empty = Root.Q("empty-state");
            _image = Root.Q("species-image");
            _name = Root.Q<Label>("species-name");
            _period = Root.Q<Label>("species-period");
            _kills = Root.Q<Label>("species-kills");
            _desc = Root.Q<Label>("species-desc");
        }

        protected override void OnShow()
        {
            _tab = 0;
            Rebuild();
        }

        protected override void OnLocaleChanged()
        {
            Rebuild();
            if (_shown != null) ShowPage(_shown);
        }

        public override void OnMapPressed() => Router.CloseAll();

        public override void Tab(int direction)
        {
            var next = _tab + direction;
            if (next < 0) { Router.Close(); return; }
            _tab = Mathf.Min(next, TabCount - 1);
            Rebuild();
            FocusFirst();
        }

        /// <summary>Species with a page that the player has met, in catalog order.</summary>
        public static List<BestiaryCatalog.Entry> SeenEntries(BestiaryCatalog catalog, SaveData data) =>
            catalog.Entries.Where(e => data.SeenSpecies.Contains(e.Id)).ToList();

        private void Rebuild()
        {
            for (var i = 0; i < TabCount; i++) _tabs[i].EnableInClassList("active", i == _tab);
            _list.Clear();
            _shown = null;
            var entries = _tab == 0 ? SeenEntries(_catalog, Services.Get<Gene.World.GameSession>().Data) : new List<BestiaryCatalog.Entry>();
            _pageRow.style.display = entries.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _empty.style.display = entries.Count > 0 ? DisplayStyle.None : DisplayStyle.Flex;
            foreach (var entry in entries)
            {
                var button = new Button { name = $"btn-species-{entry.Id}", text = Loc.Get($"bestiary.{entry.Id}.name") };
                button.AddToClassList("btn");
                button.AddToClassList("species-btn");
                var shown = entry;
                button.RegisterCallback<FocusInEvent>(_ =>
                {
                    ShowPage(shown);
                    _list.ScrollTo(button);
                });
                _list.Add(button);
            }
        }

        private void ShowPage(BestiaryCatalog.Entry entry)
        {
            _shown = entry;
            var kills = SpeciesLog.Kills(Services.Get<Gene.World.GameSession>().Data, entry.Id);
            var parts = BestiaryRules.UnlockedParts(kills);
            _image.style.backgroundImage = entry.Sprite ? new StyleBackground(entry.Sprite) : new StyleBackground(StyleKeyword.None);
            _name.text = Loc.Get($"bestiary.{entry.Id}.name");
            _period.text = Loc.Get($"bestiary.{entry.Id}.period");
            _kills.text = Loc.Fmt("bestiary.kills", kills);
            _desc.text = parts == 0
                ? Loc.Get("bestiary.unknown")
                : string.Join(" ", Enumerable.Range(1, parts).Select(n => Loc.Get($"bestiary.{entry.Id}.desc{n}")));
        }
    }
}
