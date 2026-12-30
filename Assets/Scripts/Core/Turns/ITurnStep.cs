using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>One animated part of a turn. Steps are played one after the other.</summary>
    public interface ITurnStep
    {
    }

    public interface IDamageStep : ITurnStep
    {
        IReadOnlyList<ItemHit> Hits { get; }
    }
}