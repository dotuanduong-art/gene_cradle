using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Plays one flipbook clip on an enemy and turns the sprite (drawn facing right) toward its horizontal velocity.</summary>
    public sealed class EnemyAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteFlipbook _book;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Rigidbody2D _body; // optional: without it the sprite never flips
        [SerializeField] private string _clip;
        [SerializeField] private float _flipSpeed;

        private void Start() => _book.Play(_clip);

        private void Update()
        {
            if (_body == null) return;
            var vx = _body.linearVelocity.x;
            if (Mathf.Abs(vx) > _flipSpeed) _renderer.flipX = vx < 0f;
        }
    }
}
