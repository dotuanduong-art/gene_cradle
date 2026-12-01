using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// Pure oxygen rules (D22): in low-oxygen water the store drains 1 s per s; once empty, one heart is lost every drain period.
    /// Extended gills multiply both capacity and period. Outside, the store refills to full in RefillTime.
    /// </summary>
    public sealed class OxygenModel
    {
        private float _overdue;

        public float Seconds { get; private set; } = float.PositiveInfinity; // full until the first Tick knows the capacity
        public float Fraction { get; private set; } = 1f;

        /// <summary>Returns hearts lost this step.</summary>
        public int Tick(float dt, bool inHypoxia, float capacity, float drainPeriod, float refillTime, float gillsMultiplier)
        {
            var cap = capacity * gillsMultiplier;
            var period = drainPeriod * gillsMultiplier;
            Seconds = Mathf.Min(Seconds, cap);
            var lost = 0;
            if (inHypoxia)
            {
                Seconds -= dt;
                if (Seconds < 0f)
                {
                    _overdue -= Seconds;
                    Seconds = 0f;
                    while (_overdue >= period)
                    {
                        _overdue -= period;
                        lost++;
                    }
                }
            }
            else
            {
                Seconds = Mathf.Min(cap, Seconds + cap / refillTime * dt);
                _overdue = 0f;
            }
            Fraction = Seconds / cap;
            return lost;
        }

        public void Refill()
        {
            Seconds = float.PositiveInfinity;
            Fraction = 1f;
            _overdue = 0f;
        }
    }
}
