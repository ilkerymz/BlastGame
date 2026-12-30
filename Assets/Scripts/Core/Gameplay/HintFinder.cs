using System.Collections.Generic;

namespace Blast.Core
{
    public static class HintFinder
    {
        public static Dictionary<Cube, GroupReward> FindHints(Board board)
        {
            var hints = new Dictionary<Cube, GroupReward>();

            foreach (BoardItem item in board.Items)
            {
                if (!(item is Cube cube) || hints.ContainsKey(cube))
                {
                    continue;
                }

                List<Cube> group = GroupFinder.FindCubeGroup(board, cube);
                GroupReward reward = CubeGroupRules.GetReward(group.Count);

                foreach (Cube member in group)
                {
                    hints[member] = reward;
                }
            }

            return hints;
        }
    }
}