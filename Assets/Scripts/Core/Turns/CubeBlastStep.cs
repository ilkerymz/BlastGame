using System.Collections.Generic;

namespace Blast.Core
{
    public sealed class CubeBlastStep : IDamageStep
    {
        public GridPosition TappedCell { get; }
        public IReadOnlyList<Cube> Cubes { get; }

        public SpecialItem CreatedItem { get; }

        public IReadOnlyList<ItemHit> Hits { get; }

        public CubeBlastStep(GridPosition tappedCell, IReadOnlyList<Cube> cubes, SpecialItem createdItem, IReadOnlyList<ItemHit> hits)
        {
            TappedCell = tappedCell;
            Cubes = cubes;
            CreatedItem = createdItem;
            Hits = hits;
        }
    }
}