namespace Blast.Core
{
    /// <summary>An explosion that begins at a given tick.</summary>
    public readonly struct ExplosionStart
    {
        public int Tick { get; }
        public ExplosionKind Kind { get; }
        public GridPosition Center { get; }

        /// <summary>The item that was hit and explodes now, or null for the explosion the player started.</summary>
        public SpecialItem TriggeredItem { get; }

        public ExplosionStart(int tick, ExplosionKind kind, GridPosition center, SpecialItem triggeredItem)
        {
            Tick = tick;
            Kind = kind;
            Center = center;
            TriggeredItem = triggeredItem;
        }
    }
}