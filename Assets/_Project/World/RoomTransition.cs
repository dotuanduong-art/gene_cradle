using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Door at a room edge (trigger). Touching it moves the player to TargetDoor in TargetRoom.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class RoomTransition : MonoBehaviour
    {
        private const float SpawnClearance = 1.25f; // past the door trigger, so arriving never re-triggers it

        [SerializeField] private string _id;
        [SerializeField] private string _targetRoom;
        [SerializeField] private string _targetDoor;
        [Tooltip("Unit axis pointing from the door into the room.")]
        [SerializeField] private Vector2 _inward;

        public string Id => _id;
        public string TargetRoom => _targetRoom;
        public string TargetDoor => _targetDoor;

        /// <summary>Where a player arriving through this door is placed.</summary>
        public Vector2 SpawnPoint
        {
            get
            {
                var box = GetComponent<BoxCollider2D>();
                var halfDepth = Mathf.Abs(Vector2.Dot(box.size * 0.5f, _inward));
                return (Vector2)transform.TransformPoint(box.offset) + _inward * (halfDepth + SpawnClearance);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (!rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            var rooms = Services.Get<RoomService>();
            if (!rooms.IsLoading) rooms.Enter(_targetRoom, _targetDoor);
        }
    }
}
