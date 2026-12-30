using System.Collections.Generic;
using System.Linq;

namespace Blast.Core
{
    public sealed class GoalTracker
    {
        private readonly Dictionary<ItemKind, int> _remaining = new Dictionary<ItemKind, int>();

        public IReadOnlyDictionary<ItemKind, int> Remaining => _remaining;
        public bool IsCompleted => _remaining.Values.All(count => count == 0);

        public GoalTracker(Board board)
        {
            foreach (Obstacle obstacle in board.Items.OfType<Obstacle>())
            {
                _remaining.TryGetValue(obstacle.Kind, out int count);
                _remaining[obstacle.Kind] = count + obstacle.RemainingGoal;
            }
        }

        public void Collect(IEnumerable<ItemHit> hits)
        {
            foreach (ItemHit hit in hits)
            {
                if (hit.CollectedGoal > 0)
                {
                    _remaining[hit.Item.Kind] -= hit.CollectedGoal;
                }
            }
        }
    }
}