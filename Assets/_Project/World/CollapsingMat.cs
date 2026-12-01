using System.Collections;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// Solid mat segment that falls MatCollapseDelay after the player first touches it (OnCollisionEnter2D on its own collider).
    /// Tints danger red during the delay, then collider and sprite switch off until the room scene reloads.
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class CollapsingMat : MonoBehaviour
    {
        private static readonly Color Danger = new Color32(0xD9, 0x43, 0x4B, 0xFF); // Art Bible functional palette

        [SerializeField] private WorldRules _rules;

        private bool _triggered;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_triggered || !collision.rigidbody || !collision.rigidbody.TryGetComponent<PlayerController>(out _)) return;
            _triggered = true;
            StartCoroutine(Collapse());
        }

        private IEnumerator Collapse()
        {
            var sprite = GetComponent<SpriteRenderer>();
            sprite.color = Danger;
            yield return new WaitForSeconds(_rules.MatCollapseDelay);
            GetComponent<Collider2D>().enabled = false;
            sprite.enabled = false;
        }
    }
}
