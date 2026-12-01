using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>A sponge that cannot be destroyed and does not hurt; it drags the player in its detect range towards itself, slower than they swim.</summary>
    public sealed class Vauxia : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        [SerializeField] private EnemyRules _rules;
        private readonly Senses _senses = new();

        private void FixedUpdate()
        {
            if (!_senses.TryFindPlayer(transform.position, _data.DetectRange, out var player) || !player.TryGetComponent(out Rigidbody2D body)) return;
            // Shift the position, not MovePosition: on a dynamic body MovePosition replaces the player's own velocity for the step, so they could never swim free.
            body.position = Vector2.MoveTowards(body.position, transform.position, _rules.VauxiaPullSpeed * Time.fixedDeltaTime);
        }
    }
}
