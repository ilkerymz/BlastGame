using System;

namespace Blast.Core
{
    /// <summary>Immutable cell coordinate. (0,0) is the bottom left cell, y grows upwards.</summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        /// <summary>The four direct neighbours. Diagonals are never adjacent in this game.</summary>
        public static readonly GridPosition[] Directions =
        {
            new GridPosition(0, 1), new GridPosition(1, 0), new GridPosition(0, -1), new GridPosition(-1, 0)
        };

        public int X { get; }
        public int Y { get; } 

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static GridPosition operator +(GridPosition a, GridPosition b) => new GridPosition(a.X + b.X, a.Y + b.Y);
        public static bool operator ==(GridPosition a, GridPosition b) => a.Equals(b);
        public static bool operator !=(GridPosition a, GridPosition b) => !a.Equals(b);

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X}, {Y})";
    }
}