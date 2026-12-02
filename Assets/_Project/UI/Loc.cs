using System;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Gene.UI
{
    /// <summary>
    /// UI text lookup in the "UI" string table (source: Docs/Localization/UI.csv, imported by Gene/Import UI Strings).
    /// Every visible string goes through here: Get("title.continue"). Placeholders use string.Format: Fmt("slot.rooms", 3, 10).
    /// </summary>
    public static class Loc
    {
        public const string Table = "UI";

        private static Action _changed;
        private static bool _hooked;

        /// <summary>Raised after the selected locale changes; screens re-apply their text.</summary>
        public static event Action Changed
        {
            add { Hook(); _changed += value; }
            remove => _changed -= value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _changed = null;
            if (_hooked) LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged; // domain reload is off: drop last session's hook
            _hooked = false;
        }

        private static void Hook()
        {
            if (_hooked) return;
            _hooked = true;
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        }

        private static void OnLocaleChanged(UnityEngine.Localization.Locale _) => _changed?.Invoke();

        /// <summary>The text for <paramref name="key"/> in the selected locale; the key itself when missing, so gaps are visible.</summary>
        public static string Get(string key)
        {
            var text = LocalizationSettings.StringDatabase.GetLocalizedString(Table, key);
            return string.IsNullOrEmpty(text) ? key : text;
        }

        public static string Fmt(string key, params object[] args) => string.Format(Get(key), args);
    }
}
