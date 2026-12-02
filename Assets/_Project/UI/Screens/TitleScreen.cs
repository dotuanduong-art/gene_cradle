using Gene.World;
using UnityEngine;
using UnityEngine.UIElements;
using Gene.Core;

namespace Gene.UI
{
    /// <summary>Title: Continue (most recent slot, hidden when there is none), New game, Settings (disabled until that screen exists), Quit.</summary>
    public sealed class TitleScreen : UIScreen
    {
        private Button _continue;
        private Button _settings;
        private int _recentSlot = -1;

        public override ScreenId Id => ScreenId.Title;

        protected override void OnBuilt()
        {
            _continue = Root.Q<Button>("btn-continue");
            _settings = Root.Q<Button>("btn-settings");
            _continue.clicked += () => Services.Get<GameSession>().Continue(_recentSlot);
            Root.Q<Button>("btn-new").clicked += () => Router.Open(ScreenId.SlotSelect);
            _settings.clicked += () => Router.Open(ScreenId.Settings);
            Root.Q<Button>("btn-quit").clicked += Quit;
        }

        protected override void OnShow()
        {
            _recentSlot = Services.Get<GameSession>().MostRecentSlot();
            _continue.style.display = _recentSlot >= 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _settings.SetEnabled(Router.IsRegistered(ScreenId.Settings));
        }

        public override void Cancel() { } // nothing below the title

        private static void Quit()
        {
#if !UNITY_EDITOR
            Application.Quit();
#endif
        }
    }
}
