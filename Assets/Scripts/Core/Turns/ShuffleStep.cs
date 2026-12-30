using System.Collections.Generic;

namespace Blast.Core
{
    public sealed class ShuffleStep : ITurnStep
    {
        public IReadOnlyList<ItemMove> Moves { get; }

        public ShuffleStep(IReadOnlyList<ItemMove> moves)
        {
            Moves = moves;
        }
    }
}