using System.Collections.Generic;
using System.Linq;

namespace Blast.Core
{
    public static class Shuffler
    {
        public static bool HasValidTap(Board board)
        {
            foreach (BoardItem item in board.Items)
            {
                if (item is SpecialItem)
                {
                    return true;
                }

                if (item is Cube cube && HasSameColorNeighbour(board, cube))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool TryShuffle(Board board, IRandom random, out List<ItemMove> moves)
        {
            moves = new List<ItemMove>();

            List<Cube> cubes = board.Items.OfType<Cube>().ToList();
            List<GridPosition> cells = cubes.Select(cube => cube.Origin).ToList();

            if (!TryFindAdjacentCells(cells, out int firstCell, out int secondCell)
                || !cubes.GroupBy(cube => cube.Color).Any(group => group.Count() >= 2))
            {
                return false;
            }

            Shuffle(cubes, random);
            GuaranteeGroup(cubes, firstCell, secondCell);

            foreach (Cube cube in cubes)
            {
                board.Remove(cube);
            }

            for (int i = 0; i < cubes.Count; i++)
            {
                GridPosition from = cubes[i].Origin;
                board.Place(cubes[i], cells[i]);

                if (from != cells[i])
                {
                    moves.Add(new ItemMove(cubes[i], from, cells[i], false));
                }
            }

            return true;
        }

        private static bool HasSameColorNeighbour(Board board, Cube cube)
        {
            foreach (GridPosition direction in GridPosition.Directions)
            {
                if (board[cube.Origin + direction] is Cube neighbour && neighbour.Color == cube.Color)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryFindAdjacentCells(List<GridPosition> cells, out int first, out int second)
        {
            for (first = 0; first < cells.Count; first++)
            {
                foreach (GridPosition direction in GridPosition.Directions)
                {
                    second = cells.IndexOf(cells[first] + direction);

                    if (second >= 0)
                    {
                        return true;
                    }
                }
            }

            first = second = -1;
            return false;
        }

        private static void Shuffle(List<Cube> cubes, IRandom random)
        {
            for (int i = cubes.Count - 1; i > 0; i--)
            {
                Swap(cubes, i, random.Next(i + 1));
            }
        }

        private static void GuaranteeGroup(List<Cube> cubes, int firstCell, int secondCell)
        {
            CubeColor color = cubes.GroupBy(cube => cube.Color).First(group => group.Count() >= 2).Key;

            Swap(cubes, firstCell, cubes.FindIndex(cube => cube.Color == color));
            Cube placed = cubes[firstCell];
            Swap(cubes, secondCell, cubes.FindIndex(cube => cube.Color == color && cube != placed));
        }

        private static void Swap(List<Cube> cubes, int a, int b)
        {
            (cubes[a], cubes[b]) = (cubes[b], cubes[a]);
        }
    }
}