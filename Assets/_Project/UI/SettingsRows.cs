using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

namespace Gene.UI
{
    /// <summary>The rows of each Settings group (audio, video, controls, language, assist) over a <see cref="SettingsService"/>.</summary>
    public static class SettingsRows
    {
        public static readonly string[] GroupKeys = { "settings.group.audio", "settings.group.video", "settings.group.controls", "settings.group.language", "settings.group.assist" };

        private const float VolumeStep = 0.1f;   // 10% per press, UI granularity
        private const int ShakeStep = 10;        // percent per press
        private static readonly int[] FpsCaps = { 0, 30, 60, 120 }; // 0 = unlimited
        private static readonly string[] Languages = { "vi", "en" };
        private const int ColorBlindModes = 4;   // off + three presets, labels settings.cb.0..3

        /// <summary><paramref name="refresh"/> redraws every row (after a rebind or reset).</summary>
        public static List<SettingRow>[] Build(SettingsService s, Action refresh)
        {
            var d = s.Data;
            return new[]
            {
                new List<SettingRow>
                {
                    Volume("settings.master", () => d.MasterVolume, v => d.MasterVolume = v, s),
                    Volume("settings.music", () => d.MusicVolume, v => d.MusicVolume = v, s),
                    Volume("settings.sfx", () => d.SfxVolume, v => d.SfxVolume = v, s),
                    Volume("settings.ambient", () => d.AmbientVolume, v => d.AmbientVolume = v, s),
                    Toggle("settings.subtitles", () => d.Subtitles, v => d.Subtitles = v, s), // TODO(audio): stored only
                },
                new List<SettingRow>
                {
                    Toggle("settings.fullscreen", () => d.Fullscreen, v => d.Fullscreen = v, s),
                    Resolution(s),
                    Toggle("settings.vsync", () => d.VSync, v => d.VSync = v, s),
                    Cycle("settings.fps", FpsCaps, () => d.FpsCap, v => d.FpsCap = v, v => v == 0 ? Loc.Get("settings.unlimited") : v.ToString(), s),
                    new SettingRow
                    {
                        LabelKey = "settings.shake",
                        Value = () => $"{d.ShakePercent}%",
                        Adjust = dir => { d.ShakePercent = Mathf.Clamp(d.ShakePercent + dir * ShakeStep, 0, 100); Changed(s); },
                    },
                    Toggle("settings.flash", () => d.FlashEnabled, v => d.FlashEnabled = v, s),
                },
                ControlRows(s, refresh),
                new List<SettingRow>
                {
                    new()
                    {
                        LabelKey = "settings.language",
                        Value = () => Loc.Get("settings.lang." + Languages[LanguageIndex(d)]),
                        Adjust = dir => s.SetLanguage(Languages[(LanguageIndex(d) + dir + Languages.Length) % Languages.Length]),
                    },
                },
                new List<SettingRow>
                {
                    Toggle("settings.halfdamage", () => d.HalfDamage, v => d.HalfDamage = v, s),
                    Toggle("settings.oxygenoff", () => d.OxygenTimerOff, v => d.OxygenTimerOff = v, s),
                    Toggle("settings.slow", () => d.SlowGame, v => d.SlowGame = v, s),
                    Cycle("settings.colorblind", Enumerable.Range(0, ColorBlindModes).ToArray(), () => d.ColorBlindMode, v => d.ColorBlindMode = v, v => Loc.Get("settings.cb." + v), s), // TODO(art): no palette yet, stored only
                },
            };
        }

        // Before the player has chosen, Data.Language is empty: show the locale the game actually runs in.
        private static int LanguageIndex(Gene.Core.SettingsData d) =>
            Math.Max(0, Array.IndexOf(Languages, string.IsNullOrEmpty(d.Language) ? LocalizationSettings.SelectedLocale.Identifier.Code : d.Language));

        private static void Changed(SettingsService s)
        {
            s.Save();
            s.Apply();
        }

        private static SettingRow Volume(string key, Func<float> get, Action<float> set, SettingsService s) => new()
        {
            LabelKey = key,
            Value = () => $"{Mathf.RoundToInt(get() * 100f)}%",
            Adjust = dir => { set(Mathf.Clamp01(Mathf.Round((get() + dir * VolumeStep) * 10f) / 10f)); Changed(s); },
        };

        private static SettingRow Toggle(string key, Func<bool> get, Action<bool> set, SettingsService s) => new()
        {
            LabelKey = key,
            Value = () => Loc.Get(get() ? "settings.on" : "settings.off"),
            Adjust = _ => { set(!get()); Changed(s); },
        };

        // Steps through <values>, wrapping at both ends.
        private static SettingRow Cycle<T>(string key, T[] values, Func<T> get, Action<T> set, Func<T, string> show, SettingsService s) => new()
        {
            LabelKey = key,
            Value = () => show(get()),
            Adjust = dir => { set(values[(Math.Max(0, Array.IndexOf(values, get())) + dir + values.Length) % values.Length]); Changed(s); },
        };

        private static SettingRow Resolution(SettingsService s)
        {
            var list = Screen.resolutions.Select(r => (w: r.width, h: r.height)).Distinct().ToArray();
            int Index()
            {
                var w = s.Data.ResolutionWidth > 0 ? s.Data.ResolutionWidth : Screen.width;
                var h = s.Data.ResolutionWidth > 0 ? s.Data.ResolutionHeight : Screen.height;
                return Math.Max(0, Array.FindIndex(list, r => r.w == w && r.h == h));
            }
            return new SettingRow
            {
                LabelKey = "settings.resolution",
                Value = () => list.Length == 0 ? $"{Screen.width}x{Screen.height}" : $"{list[Index()].w}x{list[Index()].h}",
                Adjust = dir =>
                {
                    if (list.Length == 0) return;
                    var next = list[(Index() + dir + list.Length) % list.Length];
                    s.Data.ResolutionWidth = next.w;
                    s.Data.ResolutionHeight = next.h;
                    Changed(s);
                },
            };
        }

        // Keyboard binding of every Gameplay action (composite parts such as Move/Up included). Gamepad rebinding is not offered yet. TODO(input)
        private static List<SettingRow> ControlRows(SettingsService s, Action refresh)
        {
            var d = s.Data;
            var rows = new List<SettingRow>
            {
                Toggle("settings.rumble", () => d.Rumble, v => d.Rumble = v, s), // TODO(rumble): stored only
                Toggle("settings.holddash", () => d.HoldToDash, v => d.HoldToDash = v, s), // TODO(dash): stored only
                new() { LabelKey = "settings.resetkeys", Activate = () => { s.ResetBindings(); refresh(); } },
            };
            foreach (var action in s.Controls.FindActionMap("Gameplay", true).actions)
            {
                for (var i = 0; i < action.bindings.Count; i++)
                {
                    var binding = action.bindings[i];
                    if (binding.isComposite || !binding.path.StartsWith("<Keyboard>")) continue;
                    var act = action;
                    var index = i;
                    var row = new SettingRow
                    {
                        LabelKey = binding.isPartOfComposite ? $"settings.key.{act.name}.{binding.name}" : $"settings.key.{act.name}",
                        Value = () => act.GetBindingDisplayString(index),
                    };
                    row.Activate = () =>
                    {
                        row.Waiting = true;
                        row.Refresh();
                        s.Rebind(act, index, () => { row.Waiting = false; refresh(); });
                    };
                    rows.Add(row);
                }
            }
            return rows;
        }
    }
}
