namespace Blast.Core
{
    public enum DamageKind
    {
        AdjacentBlast,

        Explosion
    }

    public readonly struct Damage
    {
        public int SourceId { get; }

        public DamageKind Kind { get; }

        public int Amount { get; }

        public Damage(int sourceId, DamageKind kind, int amount)
        {
            SourceId = sourceId;
            Kind = kind;
            Amount = amount;
        }
    }
}