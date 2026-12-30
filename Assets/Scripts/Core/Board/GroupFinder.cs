using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Finds connected groups with an iterative breadth first search (flood fill).</summary>
    public static class GroupFinder
    {
        /// <summary>
        /// Returns <paramref name="start"/> and every item connected to it through direct neighbours
        /// for which <paramref name="belongsToGroup"/> is true. The start item is always the first element.
        /// </summary>
        public static List<T> FindGroup<T>(Board board, T start, Predicate<T> belongsToGroup) where T : BoardItem
        {
            // The list doubles as the BFS queue: items before "next" are already expanded.
            var group = new List<T> { start };
            var visited = new HashSet<BoardItem> { start };

            for (int next = 0; next < group.Count; next++)
            {
                foreach (GridPosition direction in GridPosition.Directions)
                {
                    if (board[group[next].Origin + direction] is T neighbour
                        && belongsToGroup(neighbour)
                        && visited.Add(neighbour))
                    {
                        group.Add(neighbour);
                    }
                }
            }

            return group;
        }

        public static List<Cube> FindCubeGroup(Board board, Cube start)
        {
            return FindGroup(board, start, cube => cube.Color == start.Color);
        }

        public static List<SpecialItem> FindSpecialGroup(Board board, SpecialItem start)
        {
            return FindGroup(board, start, _ => true);
        }
    }
}