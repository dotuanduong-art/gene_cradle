using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Solid microbial-mat floor; the Burrow ability passes through it.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class MicrobialMat : MonoBehaviour, IBurrowable { }
}
