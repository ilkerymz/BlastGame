namespace Blast.Core
{
    /// <summary>The single path every damage goes through, whether it comes from a blast or an explosion.</summary>
    public static class DamageDealer
    {
        /// <summary>Damages the item, removes it from the board if it died and reports what happened.</summary>
        public static bool TryDamage(Board board, BoardItem item, Damage damage, int tick, out ItemHit hit)
        {
            var obstacle = item as Obstacle;
            int goalBefore = obstacle?.RemainingGoal ?? 0;

            if (!item.TakeDamage(damage))
            {
                hit = default;
                return false;
            }

            if (item.IsDestroyed)
            {
                board.Remove(item);
            }

            int collected = goalBefore - (obstacle?.RemainingGoal ?? 0);
            hit = new ItemHit(tick, item, item.IsDestroyed, obstacle?.Health ?? 0, collected);
            return true;
        }
    }
}