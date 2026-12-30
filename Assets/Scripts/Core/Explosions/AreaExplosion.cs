using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Damages a (2r+1)x(2r+1) square at once: radius 2 for a TNT, radius 3 for a TNT-TNT combo.</summary>
    public sealed class AreaExplosion : IExplosion
    {
        private readonly int _radius;

        public ExplosionKind Kind { get; }

        public AreaExplosion(ExplosionKind kind, int radius)
        {
            Kind = kind;
            _radius = radius;
        }

        public IEnumerable<ExplosionHit> GetHits(Board board, GridPosition center)
        {
            for (int dy = -_radius; dy <= _radius; dy++)
            {
                for (int dx = -_radius; dx <= _radius; dx++)
                {
                    GridPosition cell = center + new GridPosition(dx, dy);

                    if (board.Contains(cell))
                    {
                        yield return new ExplosionHit(cell, 0);
                    }
                }
            }
        }
    }
}