using System.Collections.Generic;

namespace Blast.Core
{
    public sealed class ExplosionStep : IDamageStep
    {
        public GridPosition Center { get; }

        public IReadOnlyList<SpecialItem> MergedItems { get; }

        public IReadOnlyList<ExplosionStart> Explosions { get; }

        public IReadOnlyList<ItemHit> Hits { get; }

        public ExplosionStep(GridPosition center, IReadOnlyList<SpecialItem> mergedItems, IReadOnlyList<ExplosionStart> explosions, IReadOnlyList<ItemHit> hits)
        {
            Center = center;
            MergedItems = mergedItems;
            Explosions = explosions;
            Hits = hits;
        }
    }
}