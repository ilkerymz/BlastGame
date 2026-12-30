using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>
    /// Horizontal and vertical rockets that start together and form a + shape.
    /// Half width 0 is one row and one column (Rocket-Rocket), half width 1 is three of each (TNT-Rocket).
    /// </summary>
    public sealed class CrossExplosion : IExplosion
    {
        private readonly int _halfWidth;

        public ExplosionKind Kind { get; }

        public CrossExplosion(ExplosionKind kind, int halfWidth)
        {
            Kind = kind;
            _halfWidth = halfWidth;
        }

        public IEnumerable<ExplosionHit> GetHits(Board board, GridPosition center)
        {
            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    int dx = Math.Abs(x - center.X);
                    int dy = Math.Abs(y - center.Y);

                    if (dx > _halfWidth && dy > _halfWidth)
                    {
                        continue;
                    }

                    int delay = Math.Max(0, Math.Max(dx, dy) - _halfWidth);
                    yield return new ExplosionHit(new GridPosition(x, y), delay);
                }
            }
        }
    }
}