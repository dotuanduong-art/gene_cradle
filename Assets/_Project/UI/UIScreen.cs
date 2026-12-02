using System.Collections.Generic;
using Gene.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>
    /// Base of every menu screen (one GameObject with a UIDocument under the UI root in Boot). Registers itself with the router in Awake,
    /// starts hidden, and gets its input from the router: Navigate moves focus through the visible enabled Buttons in document order,
    /// Submit presses the focused one. Override the virtuals for anything else. UXML text "#key" is localized by LocalizedLabels.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public abstract class UIScreen : MonoBehaviour, IScreenView
    {
        private const long PressMilliseconds = 100; // USS transition length is 0.1 s (UIUX section 4)

        private UIDocument _document;
        private LocalizedLabels _labels;
        private bool _synthetic;

        protected UIRouter Router { get; private set; }
        protected VisualElement Root => _document.rootVisualElement;

        public abstract ScreenId Id { get; }
        /// <summary>Pauses game time and switches input to the UI map while open. Every screen of chapter 1 does.</summary>
        public virtual bool Pauses => true;
        /// <summary>Name of a Gameplay action that opens this screen from gameplay (Pause, Map, Interact), or null.</summary>
        public virtual string OpenAction => null;
        /// <summary>Extra condition for OpenAction (e.g. standing on a gene cradle).</summary>
        public virtual bool CanOpen => true;

        protected virtual void Awake()
        {
            _document = GetComponent<UIDocument>();
            Router = Services.Get<UIRouter>();
            Router.Register(this);
        }

        protected virtual void OnEnable()
        {
            Root.style.display = DisplayStyle.None;
            BlockBuiltInNavigation();
            _labels = new LocalizedLabels(Root);
            Loc.Changed += OnLocaleChanged;
            OnBuilt();
        }

        protected virtual void OnDisable()
        {
            Loc.Changed -= OnLocaleChanged;
            _labels?.Dispose();
        }

        /// <summary>Once the visual tree exists: query elements and wire button clicks here.</summary>
        protected virtual void OnBuilt() { }
        /// <summary>Every time the screen becomes the visible top: refresh its content.</summary>
        protected virtual void OnShow() { }
        protected virtual void OnHide() { }
        /// <summary>Re-set texts that were written from code.</summary>
        protected virtual void OnLocaleChanged() { }

        public void Show()
        {
            Root.style.display = DisplayStyle.Flex;
            OnShow();
            FocusFirst();
        }

        public void Hide()
        {
            Root.style.display = DisplayStyle.None;
            OnHide();
        }

        /// <summary>Cancel/Back. Default closes the screen; root screens (Title, ChapterEnd) override to do nothing.</summary>
        public virtual void Cancel() => Router.Close();
        /// <summary>The UI map's Map button while this screen is on top (the Map screen closes itself here).</summary>
        public virtual void OnMapPressed() { }
        /// <summary>TabLeft/TabRight: -1 or +1.</summary>
        public virtual void Tab(int direction) { }

        public virtual void Navigate(Vector2Int step)
        {
            var list = Focusables();
            if (list.Count == 0) return;
            var index = list.IndexOf(CurrentFocus());
            var delta = step.y != 0 ? -step.y : step.x; // up and left go back in the list
            index = index < 0 ? 0 : Mathf.Clamp(index + delta, 0, list.Count - 1);
            list[index].Focus();
        }

        public virtual void Submit()
        {
            if (CurrentFocus() is Button button && button.enabledInHierarchy) Press(button);
        }

        /// <summary>Clicks a button as if confirmed from the keyboard or pad, with the 0.1 s press feedback.</summary>
        protected void Press(Button button)
        {
            // TODO(audio): UI click sound goes here, once AudioService exists.
            button.AddToClassList("pressed");
            _synthetic = true; // SendEvent may queue the event, so the flag stays up until the press feedback ends
            button.schedule.Execute(() =>
            {
                button.RemoveFromClassList("pressed");
                _synthetic = false;
            }).StartingIn(PressMilliseconds);
            using (var e = NavigationSubmitEvent.GetPooled())
            {
                e.target = button;
                button.SendEvent(e);
            }
        }

        protected VisualElement CurrentFocus() => Root.panel?.focusController?.focusedElement as VisualElement;

        protected void FocusFirst()
        {
            var list = Focusables();
            if (list.Count > 0) list[0].Focus();
        }

        /// <summary>Visible, enabled buttons in document order. Hide a group with style.display = None to take it out of navigation.</summary>
        protected List<VisualElement> Focusables()
        {
            var result = new List<VisualElement>();
            Root.Query<Button>().ForEach(b =>
            {
                if (b.enabledInHierarchy && IsShown(b)) result.Add(b);
            });
            return result;
        }

        private static bool IsShown(VisualElement element)
        {
            for (var e = element; e != null; e = e.hierarchy.parent)
                if (e.style.display.value == DisplayStyle.None) return false;
            return true;
        }

        // The panel may get its own EventSystem navigation; the router drives focus, so drop events it did not send itself.
        private void BlockBuiltInNavigation()
        {
            Root.RegisterCallback<NavigationMoveEvent>(Swallow, TrickleDown.TrickleDown);
            Root.RegisterCallback<NavigationCancelEvent>(Swallow, TrickleDown.TrickleDown);
            Root.RegisterCallback<NavigationSubmitEvent>(e => { if (!_synthetic) Swallow(e); }, TrickleDown.TrickleDown);
        }

        private void Swallow(EventBase e)
        {
            e.StopPropagation();
            Root.focusController?.IgnoreEvent(e); // stops the built-in focus move
        }
    }
}
