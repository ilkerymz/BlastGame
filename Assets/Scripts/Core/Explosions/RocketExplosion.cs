using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Two rocket parts leave the center in opposite directions and advance one cell per tick.</summary>
    public sealed class RocketExplosion : IExplosion
    {
        private readonly bool _isHorizontal;

        public ExplosionKind Kind => _isHorizontal ? ExplosionKind.HorizontalRocket : ExplosionKind.VerticalRocket;

        public RocketExplosion(RocketOrientation orientation)
        {
            _isHorizontal = orientation == RocketOrientation.Horizontal;
        }

        public IEnumerable<ExplosionHit> GetHits(Board board, GridPosition center)
        {
            int length = _isHorizontal ? board.Width : board.Height;

            for (int i = 0; i < length; i++)
            {
                GridPosition cell = _isHorizontal ? new GridPosition(i, center.Y) : new GridPosition(center.X, i);
                int distance = Math.Abs(_isHorizontal ? i - center.X : i - center.Y);
                yield return new ExplosionHit(cell, distance);
            }
        }
    }
}