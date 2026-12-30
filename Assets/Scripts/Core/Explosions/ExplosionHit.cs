namespace Blast.Core
{
    /// <summary>A cell that gets damaged, and how many ticks after the start of the explosion.</summary>
    public readonly struct ExplosionHit
    {
        public GridPosition Cell { get; }
        public int Delay { get; }

        public ExplosionHit(GridPosition cell, int delay)
        {
            Cell = cell;
            Delay = delay;
        }
    }
}