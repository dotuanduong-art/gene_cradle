namespace Gene.Combat
{
    public readonly struct Damaged
    {
        public readonly Health Target;
        public readonly DamageInfo Info;

        public Damaged(Health target, DamageInfo info)
        {
            Target = target;
            Info = info;
        }
    }

    public readonly struct Blocked
    {
        public readonly Health Target;
        public readonly DamageInfo Info;

        public Blocked(Health target, DamageInfo info)
        {
            Target = target;
            Info = info;
        }
    }

    public readonly struct Died
    {
        public readonly Health Target;

        public Died(Health target) => Target = target;
    }
}
