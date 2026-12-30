namespace Blast.Core
{
    /// <summary>One item travelling from a cell to another. Start cells of spawned items are above the grid.</summary>
    public readonly struct ItemMove
    {
        public BoardItem Item { get; }
        public GridPosition From { get; }
        public GridPosition To { get; }
        public bool IsSpawned { get; }

        public ItemMove(BoardItem item, GridPosition from, GridPosition to, bool isSpawned)
        {
            Item = item;
            From = from;
            To = to;
            IsSpawned = isSpawned;
        }
    }
}