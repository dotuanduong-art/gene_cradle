using Gene.Combat;
using Gene.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Dev
{
    /// <summary>Dev-only (Gene.Dev): F1 toggles velocity, input and swim numbers. Not player-facing text.</summary>
    public sealed class SwimDebugOverlay : MonoBehaviour
    {
        private PlayerController _player;
        private bool _visible = true;

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) _visible = !_visible;
            // Dev tool: the Player lives in Boot and this lives in a dev scene, so look it up instead of a reference.
            if (!_player) _player = FindAnyObjectByType<PlayerController>();
        }

        private void OnGUI()
        {
            if (!_visible || !_player) return;
            var p = _player.Profile;
            var v = _player.Velocity;
            var hp = _player.GetComponent<Health>().Model;
            var invuln = Mathf.Max(0f, hp.InvulnerableUntil - Time.time);
            GUI.Label(new Rect(8, 8, 420, 110),
                $"velocity {v.x:F2}, {v.y:F2}  |{v.magnitude:F2}| u/s\n" +
                $"input    {_player.MoveInput.x:F2}, {_player.MoveInput.y:F2}\n" +
                $"maxSpeed {p.MaxSpeed}  accel {p.Acceleration}  decel {p.Deceleration}\n" +
                $"health   {hp.Current}/{hp.Max}{(hp.IsDead ? "  DEAD" : invuln > 0f ? $"  invulnerable {invuln:F2}s" : "")}  (F1)");
        }
    }
}
