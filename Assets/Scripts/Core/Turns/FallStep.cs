using System.Collections.Generic;

namespace Blast.Core
{
    public sealed class FallStep : ITurnStep
    {
        public IReadOnlyList<ItemMove> Moves { get; }

        public FallStep(IReadOnlyList<ItemMove> moves)
        {
            Moves = moves;
        }
    }
}