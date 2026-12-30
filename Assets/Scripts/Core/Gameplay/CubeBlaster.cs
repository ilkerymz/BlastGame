using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Blasts a cube group: clears it, damages its neighbours and creates the special item.</summary>
    public static class CubeBlaster
    {
        /// <summary>Returns null when the group is too small to blast.</summary>
        public static CubeBlastStep TryBlast(Board board, Cube tapped, int sourceId, IRandom random)
        {
            List<Cube> group = GroupFinder.FindCubeGroup(board, tapped);

            if (!CubeGroupRules.CanBlast(group.Count))
            {
                return null;
            }

            GridPosition tappedCell = tapped.Origin;

            // Neighbours are collected while the cubes are still on the board.
            Dictionary<BoardItem, int> neighbours = CountAdjacentCubes(board, group);

            foreach (Cube cube in group)
            {
                board.Remove(cube);
            }

            List<ItemHit> hits = DamageNeighbours(board, neighbours, sourceId);
            SpecialItem created = CreateReward(CubeGroupRules.GetReward(group.Count), random);

            if (created != null)
            {
                board.Place(created, tappedCell);
            }

            return new CubeBlastStep(tappedCell, group, created, hits);
        }

        /// <summary>For every item around the group, how many cubes of the group touch it.</summary>
        private static Dictionary<BoardItem, int> CountAdjacentCubes(Board board, List<Cube> group)
        {
            var members = new HashSet<BoardItem>(group);
            var counts = new Dictionary<BoardItem, int>();

            foreach (Cube cube in group)
            {
                foreach (GridPosition direction in GridPosition.Directions)
                {
                    BoardItem neighbour = board[cube.Origin + direction];

                    if (neighbour != null && !members.Contains(neighbour))
                    {
                        counts.TryGetValue(neighbour, out int count);
                        counts[neighbour] = count + 1;
                    }
                }
            }

            return counts;
        }

        private static List<ItemHit> DamageNeighbours(Board board, Dictionary<BoardItem, int> neighbours, int sourceId)
        {
            var hits = new List<ItemHit>();

            foreach (KeyValuePair<BoardItem, int> neighbour in neighbours)
            {
                var damage = new Damage(sourceId, DamageKind.AdjacentBlast, neighbour.Value);

                if (DamageDealer.TryDamage(board, neighbour.Key, damage, 0, out ItemHit hit))
                {
                    hits.Add(hit);
                }
            }

            return hits;
        }

        private static SpecialItem CreateReward(GroupReward reward, IRandom random)
        {
            switch (reward)
            {
                case GroupReward.Rocket:
                    return new Rocket(random.Next(2) == 0 ? RocketOrientation.Horizontal : RocketOrientation.Vertical);
                case GroupReward.Tnt:
                    return new Tnt();
                default:
                    return null;
            }
        }
    }
}