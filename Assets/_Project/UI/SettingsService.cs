using System;
using System.Collections;
using Gene.Combat;
using Gene.Core;
using Gene.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Gene.UI
{
    /// <summary>
    /// Lives under the UI root in Boot. Loads settings.json at start, applies every option that has a hook today and saves on change.
    /// The Settings screen edits <see cref="Data"/> and calls <see cref="Apply"/>.
    /// </summary>
    [DefaultExecutionOrder(-900)] // after Bootstrapper (GamePause), before the router and screens
    public sealed class SettingsService : MonoBehaviour
    {
        private const float UiResumeDelay = 0.15f; // seconds the UI map stays off after a rebind, so the key that ended it is not also a "Submit"

        [SerializeField] private InputActionAsset _controls;
        [SerializeField] private FeedbackSettings _feedback;
        [SerializeField] private AssistRules _assist;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private PlayerOxygen _playerOxygen;

        private SettingsStore _store;
        private GamePause _pause;
        private InputActionRebindingExtensions.RebindingOperation _rebind;

        public SettingsData Data { get; private set; }
        public InputActionAsset Controls => _controls;
        public AssistRules Assist => _assist;
        public bool IsRebinding => _rebind != null;
        /// <summary>Where settings.json lives; tests point it at a temp folder before <see cref="Reload"/>.</summary>
        public string Path { get; set; }

        private void Awake()
        {
            Services.Register(this);
            _pause = Services.Get<GamePause>();
            Path = System.IO.Path.Combine(Application.persistentDataPath, "settings.json");
            Reload();
        }

        private void OnDestroy() => _rebind?.Dispose();

        public void Reload()
        {
            _store = new SettingsStore(Path);
            Data = _store.Load();
            ApplyBindings();
            Apply();
        }

        public void Save() => _store.Save(Data);

        public void Apply()
        {
            ApplyLanguage();
            Screen.fullScreenMode = Data.Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (Data.ResolutionWidth > 0) Screen.SetResolution(Data.ResolutionWidth, Data.ResolutionHeight, Screen.fullScreenMode);
            QualitySettings.vSyncCount = Data.VSync ? 1 : 0;
            Application.targetFrameRate = Data.FpsCap > 0 ? Data.FpsCap : -1; // -1 = platform default; ignored while VSync is on

            _feedback.ShakeEnabled = Data.ShakePercent > 0;
            _feedback.ShakeStrength = Data.ShakePercent / 100f;
            _feedback.FlashEnabled = Data.FlashEnabled;

            if (_playerHealth) _playerHealth.DamageScale = Data.HalfDamage ? _assist.DamageTakenScale : 1f;
            if (_playerOxygen) _playerOxygen.TimerOff = Data.OxygenTimerOff;
            _pause.BaseScale = Data.SlowGame ? _assist.SlowGameScale : 1f;
            _pause.Apply(); // a pause or hitstop in progress keeps winning: Resolve is 0 while paused, hitstop restores the base on its own
        }

        public void SetLanguage(string code)
        {
            Data.Language = code;
            ApplyLanguage();
            Save();
        }

        private void ApplyLanguage()
        {
            if (string.IsNullOrEmpty(Data.Language)) return;
            var locale = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(Data.Language));
            if (locale != null && locale != LocalizationSettings.SelectedLocale) LocalizationSettings.SelectedLocale = locale;
        }

        // Overrides live on the shared asset; domain reload is off, so always replace what an earlier session left there.
        private void ApplyBindings()
        {
            if (string.IsNullOrEmpty(Data.BindingOverrides)) _controls.RemoveAllBindingOverrides();
            else _controls.LoadBindingOverridesFromJson(Data.BindingOverrides);
        }

        public void ResetBindings()
        {
            Data.BindingOverrides = "";
            ApplyBindings();
            Save();
        }

        /// <summary>Waits for the next keyboard key for one binding of <paramref name="action"/>. Escape cancels. <paramref name="done"/> runs either way.</summary>
        public void Rebind(InputAction action, int bindingIndex, Action done)
        {
            if (IsRebinding) return;
            var ui = _controls.FindActionMap("UI", true);
            ui.Disable(); // so the key being pressed is not also a menu action
            _rebind = action.PerformInteractiveRebinding(bindingIndex)
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(op => FinishRebind(ui, done, true))
                .OnCancel(op => FinishRebind(ui, done, false))
                .Start();
        }

        private void FinishRebind(InputActionMap ui, Action done, bool changed)
        {
            _rebind.Dispose();
            _rebind = null;
            if (changed)
            {
                Data.BindingOverrides = _controls.SaveBindingOverridesAsJson();
                Save();
            }
            done();
            StartCoroutine(ResumeUi(ui));
        }

        private IEnumerator ResumeUi(InputActionMap ui)
        {
            yield return new WaitForSecondsRealtime(UiResumeDelay);
            if (_pause.IsPaused) ui.Enable();
        }
    }
}
