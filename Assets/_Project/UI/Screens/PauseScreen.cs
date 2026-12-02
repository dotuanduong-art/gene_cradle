using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>Pause (Pause action during play): Resume, Settings (disabled until that screen exists), Back to title (saves first).</summary>
    public sealed class PauseScreen : UIScreen
    {
        private Button _settings;

        public override ScreenId Id => ScreenId.Pause;
        public override string OpenAction => "Pause";

        protected override void OnBuilt()
        {
            _settings = Root.Q<Button>("btn-settings");
            Root.Q<Button>("btn-resume").clicked += Router.Close;
            _settings.clicked += () => Router.Open(ScreenId.Settings);
            Root.Q<Button>("btn-title").clicked += Router.ReturnToTitle;
        }

        protected override void OnShow() => _settings.SetEnabled(Router.IsRegistered(ScreenId.Settings));
    }
}
