using System.Collections.Generic;
using System.Linq;

namespace Blast.Core
{
    /// <summary>
    /// Simulates an explosion and everything it triggers on a discrete timeline. Time is counted in ticks:
    /// a rocket advances one cell per tick. The simulation runs instantly; the ticks are only recorded, so
    /// the presentation can replay the hits at the right moment.
    /// </summary>
    public sealed class ExplosionChain
    {
        /// <summary>Pause between a special item being hit and its own explosion.</summary>
        public const int ChainDelay = 2;

        private readonly Board _board;
        private readonly SourceIdGenerator _sourceIds;

        // Pending hits grouped by tick. The sorted keys give the time order, the queues keep the insertion
        // order inside a tick, which makes the result deterministic.
        private readonly SortedDictionary<int, Queue<PendingHit>> _timeline = new SortedDictionary<int, Queue<PendingHit>>();

        private readonly List<ExplosionStart> _explosions = new List<ExplosionStart>();
        private readonly List<ItemHit> _hits = new List<ItemHit>();

        private ExplosionChain(Board board, SourceIdGenerator sourceIds)
        {
            _board = board;
            _sourceIds = sourceIds;
        }

        /// <summary>Explodes the tapped special item, merged with all special items connected to it.</summary>
        public static ExplosionStep Run(Board board, SpecialItem tapped, SourceIdGenerator sourceIds)
        {
            var chain = new ExplosionChain(board, sourceIds);
            GridPosition center = tapped.Origin;
            List<SpecialItem> group = GroupFinder.FindSpecialGroup(board, tapped);

            // Merged items leave the board first: only the combo explodes, their own explosions are ignored.
            foreach (SpecialItem item in group)
            {
                board.Remove(item);
            }

            chain.Start(ExplosionSelector.Select(group), center, 0, null);
            chain.Resolve();

            return new ExplosionStep(center, group, chain._explosions, chain._hits);
        }

        private void Start(IExplosion explosion, GridPosition center, int tick, SpecialItem triggeredItem)
        {
            int sourceId = _sourceIds.Next();
            _explosions.Add(new ExplosionStart(tick, explosion.Kind, center, triggeredItem));

            foreach (ExplosionHit hit in explosion.GetHits(_board, center))
            {
                Schedule(tick + hit.Delay, new PendingHit(hit.Cell, sourceId));
            }
        }

        private void Schedule(int tick, PendingHit hit)
        {
            if (!_timeline.TryGetValue(tick, out Queue<PendingHit> hits))
            {
                hits = new Queue<PendingHit>();
                _timeline.Add(tick, hits);
            }

            hits.Enqueue(hit);
        }

        private void Resolve()
        {
            while (_timeline.Count > 0)
            {
                int tick = _timeline.Keys.First(); // the keys are sorted
                Queue<PendingHit> hits = _timeline[tick];
                _timeline.Remove(tick);

                // Chained explosions always start on a later tick, so this queue does not grow while it is read.
                foreach (PendingHit hit in hits)
                {
                    Apply(hit, tick);
                }
            }
        }

        private void Apply(PendingHit pending, int tick)
        {
            BoardItem item = _board[pending.Cell];

            if (item == null)
            {
                return;
            }

            var damage = new Damage(pending.SourceId, DamageKind.Explosion, 1);

            if (!DamageDealer.TryDamage(_board, item, damage, tick, out ItemHit hit))
            {
                return;
            }

            // The item is already off the board here, so it can neither be hit nor explode a second time.
            if (item is SpecialItem special)
            {
                Start(special.CreateExplosion(), special.Origin, tick + ChainDelay, special);
            }
            else
            {
                _hits.Add(hit);
            }
        }

        private readonly struct PendingHit
        {
            public readonly GridPosition Cell;
            public readonly int SourceId;

            public PendingHit(GridPosition cell, int sourceId)
            {
                Cell = cell;
                SourceId = sourceId;
            }
        }
    }
}