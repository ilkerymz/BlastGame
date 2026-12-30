using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Strategy that describes the shape of an explosion. It knows nothing about items or damage.</summary>
    public interface IExplosion
    {
        ExplosionKind Kind { get; }

        /// <summary>Every affected cell inside the board, each cell at most once.</summary>
        IEnumerable<ExplosionHit> GetHits(Board board, GridPosition center);
    }
}