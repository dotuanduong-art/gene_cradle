using System.Collections;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>
    /// Elite V2, Năm Mắt (LDD §3): closes in, then alternates a proboscis grab that drags the player to its mouth (mash to escape)
    /// and a proboscis sweep (pogo on its head to stay safe).
    /// </summary>
    public sealed class Opabinia : Boss
    {
        private const float ApproachTimeout = 3f; // shortcut: pacing constant, move to Balance if it needs tuning

        [SerializeField] private Transform _mouth;
        [SerializeField] private Vector2 _grabCenter; // geometry, facing right
        [SerializeField] private Vector2 _grabSize;
        [SerializeField] private Vector2 _sweepCenter;
        [SerializeField] private Vector2 _sweepSize;

        private bool _sweepNext;

        protected override IEnumerator Act()
        {
            yield return Approach(_grabCenter.x, ApproachTimeout, Data.Speed);
            if (_sweepNext)
            {
                var sweep = Attack("opabinia_sweep");
                yield return Telegraph(sweep);
                Strike(sweep, _sweepCenter, _sweepSize);
            }
            else
            {
                var grab = Attack("opabinia_grab");
                yield return Telegraph(grab);
                yield return Grab(grab, _grabCenter, _grabSize, _mouth);
            }
            _sweepNext = !_sweepNext;
        }
    }
}
