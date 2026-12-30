using System;
using System.Collections.Generic;

namespace Blast.Core
{
    public sealed class LevelDefinition
    {
        public const int MinGridSize = 6;
        public const int MaxGridSize = 10;

        public int Number { get; }
        public int Width { get; }
        public int Height { get; }
        public int MoveCount { get; }

        public IReadOnlyList<string> Cells { get; }

        public LevelDefinition(int number, int width, int height, int moveCount, IReadOnlyList<string> cells)
        {
            Require(number > 0, $"Invalid level number {number}.");
            Require(IsValidSize(width) && IsValidSize(height), $"Level {number}: invalid grid size {width}x{height}.");
            Require(moveCount > 0, $"Level {number}: invalid move count {moveCount}.");
            Require(cells != null && cells.Count == width * height, $"Level {number}: the grid must have {width * height} cells.");

            Number = number;
            Width = width;
            Height = height;
            MoveCount = moveCount;
            Cells = cells;
        }

        private static bool IsValidSize(int size) => size >= MinGridSize && size <= MaxGridSize;

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new LevelFormatException(message);
            }
        }
    }

    public sealed class LevelFormatException : Exception
    {
        public LevelFormatException(string message) : base(message)
        {
        }
    }
}