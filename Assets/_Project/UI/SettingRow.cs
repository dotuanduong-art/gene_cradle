using System;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>One line of the Settings screen: "label: value". Left/right call <see cref="Adjust"/>, Submit calls <see cref="Activate"/> (or Adjust(+1) when there is none).</summary>
    public sealed class SettingRow
    {
        public string LabelKey;
        public Func<string> Value;
        public Action<int> Adjust;
        public Action Activate;
        /// <summary>Shown instead of the value while a key is awaited (rebinding).</summary>
        public bool Waiting;
        public Button Button;

        public void Refresh()
        {
            var label = Loc.Get(LabelKey);
            Button.text = Value == null ? label : $"{label}: {(Waiting ? Loc.Get("settings.press.key") : Value())}";
        }
    }
}
