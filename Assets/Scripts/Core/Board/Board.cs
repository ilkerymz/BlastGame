using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>
    /// Owns the grid and is the only class allowed to change which item sits in which cell.
    /// An item bigger than 1x1 is referenced by every cell it covers.
    /// </summary>
    public sealed class Board
    {
        private readonly BoardItem[,] _cells;

        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            Width = width;
            Height = height;
            _cells = new BoardItem[width, height];
        }

        public BoardItem this[GridPosition position] => Contains(position) ? _cells[position.X, position.Y] : null;

        public bool Contains(GridPosition position)
        {
            return position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;
        }

        public void Place(BoardItem item, GridPosition origin)
        {
            foreach (GridPosition cell in item.CellsAt(origin))
            {
                if (!Contains(cell) || _cells[cell.X, cell.Y] != null)
                {
                    throw new InvalidOperationException($"{item.Kind} cannot be placed at {origin}: {cell} is not free.");
                }
            }

            foreach (GridPosition cell in item.CellsAt(origin))
            {
                _cells[cell.X, cell.Y] = item;
            }

            item.Origin = origin;
        }

        public void Remove(BoardItem item)
        {
            foreach (GridPosition cell in item.CellsAt(item.Origin))
            {
                if (_cells[cell.X, cell.Y] != item)
                {
                    throw new InvalidOperationException($"{item.Kind} is not on the board at {cell}.");
                }

                _cells[cell.X, cell.Y] = null;
            }
        }

        public void Move(BoardItem item, GridPosition newOrigin)
        {
            Remove(item);
            Place(item, newOrigin);
        }

        public IEnumerable<BoardItem> Items
        {
            get
            {
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        BoardItem item = _cells[x, y];

                        // A 2x2 item is stored in 4 cells; report it only from its origin.
                        if (item != null && item.Origin.X == x && item.Origin.Y == y)
                        {
                            yield return item;
                        }
                    }
                }
            }
        }
    }
}