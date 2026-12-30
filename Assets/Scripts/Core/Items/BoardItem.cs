using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Base of everything that can sit in the grid.</summary>
    public abstract class BoardItem
    {
        public GridPosition Origin { get; internal set; }

        public bool IsDestroyed { get; protected set; }

        public abstract ItemKind Kind { get; }
        public abstract bool CanFall { get; }

        public virtual int Width => 1;
        public virtual int Height => 1;

        public abstract bool TakeDamage(Damage damage);

        public IEnumerable<GridPosition> CellsAt(GridPosition origin)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    yield return new GridPosition(origin.X + x, origin.Y + y);
                }
            }
        }
    }
}