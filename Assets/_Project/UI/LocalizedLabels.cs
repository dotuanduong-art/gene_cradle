using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// UXML text convention: a Label/Button whose text is "#some.key" is a localization key. Construct one per screen root;
    /// it replaces every such text now and again whenever the locale changes. Dispose when the screen goes away.
    /// Text set from code (numbers, names) calls Loc.Get itself and refreshes in UIScreen.OnLocaleChanged.
    /// </summary>
    public sealed class LocalizedLabels : IDisposable
    {
        public const string Prefix = "#";

        private readonly List<(TextElement element, string key)> _entries = new();

        public LocalizedLabels(VisualElement root)
        {
            root.Query<TextElement>().ForEach(e =>
            {
                if (e.text != null && e.text.StartsWith(Prefix)) _entries.Add((e, e.text.Substring(Prefix.Length)));
            });
            Apply();
            Loc.Changed += Apply;
        }

        public void Apply()
        {
            foreach (var (element, key) in _entries) element.text = Loc.Get(key);
        }

        public void Dispose() => Loc.Changed -= Apply;
    }
}
