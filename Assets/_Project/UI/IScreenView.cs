namespace Gene.UI
{
    /// <summary>What ScreenStack needs from a screen; UIScreen implements it, tests use fakes.</summary>
    public interface IScreenView
    {
        ScreenId Id { get; }
        /// <summary>True: game time stops and gameplay input is off while this screen is open.</summary>
        bool Pauses { get; }
        void Show();
        void Hide();
    }
}
