using System;

namespace Gene.Core
{
    /// <summary>
    /// Per-machine player settings (UIUX section 4), saved as settings.json. Defaults are the shipped settings (preferences, not balance);
    /// JsonUtility keeps them for fields an older file does not have.
    /// </summary>
    [Serializable]
    public sealed class SettingsData
    {
        // Audio: stored only until AudioService exists. TODO(audio)
        public float MasterVolume = 1f, MusicVolume = 1f, SfxVolume = 1f, AmbientVolume = 1f;
        public bool Subtitles = true;

        // Video
        public bool Fullscreen = true;
        public int ResolutionWidth, ResolutionHeight; // 0 = leave as is
        public bool VSync = true;
        public int FpsCap; // 0 = unlimited
        public int ShakePercent = 100;
        public bool FlashEnabled = true;

        // Controls
        public string BindingOverrides = "";
        public bool Rumble = true; // stored only: no rumble code yet. TODO(rumble)
        public bool HoldToDash;    // stored only: TODO(dash) needs a Hold interaction on Dash and PlayerController support

        public string Language = ""; // "" = not chosen yet: keep the locale the game started with

        // Assist (the numbers live in AssistRules)
        public bool HalfDamage;
        public bool OxygenTimerOff;
        public bool SlowGame;
        public int ColorBlindMode; // 0 off; stored only, no palette exists yet. TODO(art)
    }
}
