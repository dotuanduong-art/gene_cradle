using System;
using System.Collections.Generic;
using Gene.Core;

namespace Gene.UI
{
    /// <summary>
    /// The pure core of the router: a stack of open screens (only the top is shown) plus the pause count.
    /// Each open pausing screen holds one GamePause.Push.
    /// </summary>
    public sealed class ScreenStack
    {
        private readonly Dictionary<ScreenId, IScreenView> _views = new();
        private readonly List<IScreenView> _open = new();
        private readonly GamePause _pause;

        public ScreenStack(GamePause pause) => _pause = pause;

        public int Count => _open.Count;
        public IScreenView Top => _open.Count > 0 ? _open[_open.Count - 1] : null;

        public void Register(IScreenView view) => _views[view.Id] = view;
        public bool IsRegistered(ScreenId id) => _views.ContainsKey(id);
        public bool IsOpen(ScreenId id) => _open.Exists(v => v.Id == id);

        /// <summary>Opens on top of the stack and hides the screen below. Ignored when it is already open.</summary>
        public void Open(ScreenId id)
        {
            if (!_views.TryGetValue(id, out var view)) throw new InvalidOperationException($"Screen {id} is not registered.");
            if (IsOpen(id)) return;
            Top?.Hide();
            _open.Add(view);
            if (view.Pauses) _pause.Push();
            view.Show();
        }

        /// <summary>Closes the top screen and shows the one below. No-op when nothing is open.</summary>
        public void Close()
        {
            var top = Top;
            if (top == null) return;
            _open.RemoveAt(_open.Count - 1);
            top.Hide();
            if (top.Pauses) _pause.Pop();
            Top?.Show();
        }

        public void CloseAll()
        {
            while (_open.Count > 0) Close();
        }

        /// <summary>Closes everything, then opens <paramref name="id"/> as the only screen.</summary>
        public void OpenRoot(ScreenId id)
        {
            CloseAll();
            Open(id);
        }
    }
}
