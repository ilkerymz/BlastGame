using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>
    /// Settles the board after a turn: items drop straight down and new cubes enter from the top.
    /// Items that cannot fall split a column in independent segments, so nothing passes through them
    /// and the cells under them stay empty.
    /// </summary>
    public static class Gravity
    {
        public static List<ItemMove> Settle(Board board, Func<Cube> createCube)
        {
            var moves = new List<ItemMove>();

            for (int x = 0; x < board.Width; x++)
            {
                int lowestFreeY = DropExistingItems(board, x, moves);
                SpawnNewCubes(board, x, lowestFreeY, createCube, moves);
            }

            return moves;
        }

        private static int DropExistingItems(Board board, int x, List<ItemMove> moves)
        {
            int targetY = 0;

            for (int y = 0; y < board.Height; y++)
            {
                var from = new GridPosition(x, y);
                BoardItem item = board[from];

                if (item == null)
                {
                    continue;
                }

                if (!item.CanFall)
                {
                    targetY = y + 1;
                    continue;
                }

                if (targetY != y)
                {
                    var to = new GridPosition(x, targetY);
                    board.Move(item, to);
                    moves.Add(new ItemMove(item, from, to, false));
                }

                targetY++;
            }

            return targetY;
        }

        private static void SpawnNewCubes(Board board, int x, int lowestFreeY, Func<Cube> createCube, List<ItemMove> moves)
        {
            for (int y = lowestFreeY; y < board.Height; y++)
            {
                Cube cube = createCube();
                var to = new GridPosition(x, y);

                var from = new GridPosition(x, board.Height + (y - lowestFreeY));

                board.Place(cube, to);
                moves.Add(new ItemMove(cube, from, to, true));
            }
        }
    }
}