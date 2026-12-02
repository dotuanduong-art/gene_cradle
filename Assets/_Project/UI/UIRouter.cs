using System.Collections;
using System.Collections.Generic;
using Gene.Core;
using Gene.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.UI
{
    /// <summary>
    /// Lives in Boot (under the UI root). Owns the stack of open screens, the pause (via GamePause) and the input maps:
    /// Gameplay while no screen is open, UI while one is. Reads the UI actions every frame and forwards them to the top screen.
    /// Screens register themselves in Awake; a screen's OpenAction (Pause, Map, Interact) opens it from gameplay.
    /// </summary>
    [DefaultExecutionOrder(-800)] // after Bootstrapper (GamePause), before the screens
    public sealed class UIRouter : MonoBehaviour
    {
        /// <summary>Boot opens the title screen on start. Tests that load Boot and drive the player directly turn this off first.</summary>
        public static bool OpenTitleOnStart = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => OpenTitleOnStart = true;

        [SerializeField] private InputActionAsset _controls;

        private readonly List<UIScreen> _screens = new();
        private readonly NavStepper _stepper = new();
        private ScreenStack _stack;
        private GamePause _pause;
        private GameSession _session;
        private RoomService _rooms;
        private InputActionMap _gameplay;
        private InputActionMap _ui;
        private bool _wasPlaying;

        public UIScreen Top => _stack.Top as UIScreen;
        public bool HasOpenScreen => _stack.Count > 0;
        public bool IsRegistered(ScreenId id) => _stack.IsRegistered(id);
        public bool IsOpen(ScreenId id) => _stack.IsOpen(id);
        /// <summary>The UI map's Submit key or button is down right now (hold-to-confirm reads it).</summary>
        public bool SubmitHeld => _ui.FindAction("Submit", true).IsPressed();

        private void Awake()
        {
            Services.Register(this);
            _pause = Services.Get<GamePause>();
            _stack = new ScreenStack(_pause);
            _pause.Changed += OnPauseChanged;
            _gameplay = _controls.FindActionMap("Gameplay", true);
            _ui = _controls.FindActionMap("UI", true);
        }

        private void Start() // after every Awake: GameSession and RoomService are registered
        {
            _session = Services.Get<GameSession>();
            _rooms = Services.Get<RoomService>();
            _gameplay.Enable(); // the Pause/Map/Interact actions are enabled by nobody else
            _ui.Disable();
            if (OpenTitleOnStart && !_session.IsPlaying) OpenRoot(ScreenId.Title);
        }

        private void OnDestroy()
        {
            _pause.Changed -= OnPauseChanged;
            _ui.Disable();
            if (_pause.IsPaused) Time.timeScale = _pause.BaseScale; // never leave time frozen behind a reloaded Boot
        }

        public void Register(UIScreen screen)
        {
            _screens.Add(screen);
            _stack.Register(screen);
        }

        public void Open(ScreenId id) => _stack.Open(id);
        public void Close() => _stack.Close();
        public void CloseAll() => _stack.CloseAll();
        public void OpenRoot(ScreenId id) => _stack.OpenRoot(id);

        /// <summary>Saves, leaves the slot, unloads the room, then shows the title.</summary>
        private bool _leaving; // menus ignore input while the room unloads (no Resume, no second Back to title)

        public void ReturnToTitle()
        {
            if (!_leaving) StartCoroutine(ReturnToTitleRoutine());
        }

        private IEnumerator ReturnToTitleRoutine()
        {
            _leaving = true;
            _session.EndSession();
            yield return _rooms.Leave();
            _leaving = false;
            OpenRoot(ScreenId.Title);
        }

        // Also the test seam: the same calls the UI actions make.
        public void Navigate(Vector2Int step) => (_leaving ? null : Top)?.Navigate(step);
        public void Submit() => (_leaving ? null : Top)?.Submit();
        public void Cancel() => (_leaving ? null : Top)?.Cancel();
        public void Tab(int direction) => (_leaving ? null : Top)?.Tab(direction);

        private void OnPauseChanged()
        {
            _pause.Apply();
            if (_pause.IsPaused) { _gameplay.Disable(); _ui.Enable(); }
            else { _ui.Disable(); _gameplay.Enable(); }
        }

        private void Update()
        {
            var playing = _session.IsPlaying;
            if (playing && !_wasPlaying) CloseAll(); // a game was started (title, tests): menus make way
            _wasPlaying = playing;

            if (_stack.Count == 0) PollOpenActions();
            else PollUi();
        }

        private void PollOpenActions()
        {
            if (!_session.IsPlaying || _session.IsRespawning || _rooms.IsLoading) return;
            foreach (var screen in _screens)
            {
                if (screen.OpenAction == null || !screen.CanOpen) continue;
                if (!_gameplay.FindAction(screen.OpenAction, true).WasPressedThisFrame()) continue;
                Open(screen.Id);
                return;
            }
        }

        private void PollUi()
        {
            var step = _stepper.Poll(_ui.FindAction("Navigate", true).ReadValue<Vector2>());
            if (step != Vector2Int.zero) Navigate(step);
            if (_ui.FindAction("Submit", true).WasPressedThisFrame()) Submit();
            if (_ui.FindAction("Cancel", true).WasPressedThisFrame() || _ui.FindAction("Pause", true).WasPressedThisFrame()) Cancel();
            if (_ui.FindAction("TabLeft", true).WasPressedThisFrame()) Tab(-1);
            if (_ui.FindAction("TabRight", true).WasPressedThisFrame()) Tab(1);
            if (_ui.FindAction("Map", true).WasPressedThisFrame()) Top?.OnMapPressed();
        }
    }
}
