using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Flock numbers from AI quái.csv (D46). No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Flock Settings")]
    public sealed class FlockSettings : ScriptableObject
    {
        [SerializeField] private float _neighborRadius;
        [SerializeField] private float _separationDistance;
        [SerializeField] private float _separationWeight;
        [SerializeField] private float _alignmentWeight;
        [SerializeField] private float _cohesionWeight;
        [SerializeField] private float _fleeWeight;
        [SerializeField] private int _maxPerRoom;

        public float NeighborRadius => _neighborRadius;
        public float SeparationDistance => _separationDistance;
        public float SeparationWeight => _separationWeight;
        public float AlignmentWeight => _alignmentWeight;
        public float CohesionWeight => _cohesionWeight;
        public float FleeWeight => _fleeWeight;
        public int MaxPerRoom => _maxPerRoom;
    }
}
