namespace Blast.Core
{
    /// <summary>
    /// A snapshot of one damage. The board is already in its final state when the presentation reads this,
    /// so the values are copied instead of being read from the item.
    /// </summary>
    public readonly struct ItemHit
    {
        public int Tick { get; }
        public BoardItem Item { get; }
        public bool IsDestroyed { get; }
        public int RemainingHealth { get; }
        public int CollectedGoal { get; }

        public ItemHit(int tick, BoardItem item, bool isDestroyed, int remainingHealth, int collectedGoal)
        {
            Tick = tick;
            Item = item;
            IsDestroyed = isDestroyed;
            RemainingHealth = remainingHealth;
            CollectedGoal = collectedGoal;
        }
    }
}