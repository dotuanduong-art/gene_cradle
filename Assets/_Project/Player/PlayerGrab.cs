using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Player
{
    /// <summary>
    /// The player held by a boss (LDD §7): pinned to its mouth, mash Bite to break free. Dorsal spines hurt the grabber on contact.
    /// A dash makes the player slip any grab.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerGrab : MonoBehaviour, IGrabbable
    {
        [SerializeField] private InputActionReference _bite;

        private PlayerController _player;
        private Transform _mouth;
        private int _pressesLeft;

        public bool IsHeld => _mouth;

        private void Awake() => _player = GetComponent<PlayerController>();

        public bool TryGrab(Transform mouth, int escapePresses)
        {
            var ctx = _player.Context;
            if (IsHeld || ctx.IsBurrowed || ctx.Health.IsDead || Time.time < ctx.DashingUntil) return false;
            _mouth = mouth;
            _pressesLeft = escapePresses;
            var spines = Services.Get<EvolutionService>().Stats.SpineDamage;
            if (spines > 0 && mouth.GetComponentInParent<Health>() is { } grabber)
                grabber.TakeDamage(new DamageInfo(spines, (Vector2)(mouth.position - transform.position)));
            return true;
        }

        public void Release()
        {
            if (!IsHeld) return;
            _mouth = null;
            _player.Context.LocomotionPausedUntil = Time.time;
        }

        private void Update()
        {
            if (IsHeld && _bite.action.WasPressedThisFrame() && --_pressesLeft <= 0) Release();
        }

        private void FixedUpdate()
        {
            if (!IsHeld) return;
            if (!_mouth.gameObject.activeInHierarchy || _player.Context.Health.IsDead)
            {
                Release();
                return;
            }
            var ctx = _player.Context;
            ctx.LocomotionPausedUntil = Time.time + Time.fixedDeltaTime * 2f;
            ctx.Rb.position = _mouth.position;
            ctx.Rb.linearVelocity = Vector2.zero;
        }

        private void OnDisable() => Release();
    }
}
