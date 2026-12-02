using Gene.Core;
using Gene.World;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>Opens on ChapterCompleted: play time, deaths, secrets found, species seen. Continue goes back to the title (no chapter 2 yet).</summary>
    public sealed class ChapterEndScreen : UIScreen
    {
        private EventBus _bus;
        private Label _time, _deaths, _secrets, _species;

        public override ScreenId Id => ScreenId.ChapterEnd;

        protected override void OnBuilt()
        {
            _time = Root.Q<Label>("stat-time");
            _deaths = Root.Q<Label>("stat-deaths");
            _secrets = Root.Q<Label>("stat-secrets");
            _species = Root.Q<Label>("stat-species");
            Root.Q<Button>("btn-continue").clicked += Router.ReturnToTitle;
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<ChapterCompleted>(OnCompleted);
        }

        protected override void OnDisable()
        {
            _bus?.Unsubscribe<ChapterCompleted>(OnCompleted);
            base.OnDisable();
        }

        private void OnCompleted(ChapterCompleted e) => Router.Open(ScreenId.ChapterEnd);

        protected override void OnShow() => Refresh();
        protected override void OnLocaleChanged() => Refresh();

        public override void Cancel() { } // only Continue leaves

        private void Refresh()
        {
            var data = Services.Get<GameSession>().Data;
            _time.text = Loc.Fmt("end.time", UIFormat.PlayTime(data.PlayTimeSeconds));
            _deaths.text = Loc.Fmt("end.deaths", data.Deaths);
            _secrets.text = Loc.Fmt("end.secrets", data.CollectedSecrets.Count);
            _species.text = Loc.Fmt("end.species", data.SeenSpecies.Count);
        }
    }
}
