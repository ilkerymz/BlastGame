using System;
using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>Turns the item codes of a level file into items on a board.</summary>
    public sealed class BoardBuilder
    {
        private const string ChaliceBoxOrigin = "cbBL";

        private static readonly Dictionary<string, GridPosition> ChaliceBoxParts = new Dictionary<string, GridPosition>
        {
            { "cbBR", new GridPosition(1, 0) },
            { "cbTL", new GridPosition(0, 1) },
            { "cbTR", new GridPosition(1, 1) }
        };

        private readonly Dictionary<string, Func<BoardItem>> _creators;

        public BoardBuilder(CubeFactory cubeFactory)
        {
            _creators = new Dictionary<string, Func<BoardItem>>
            {
                { "r", () => new Cube(CubeColor.Red) },
                { "g", () => new Cube(CubeColor.Green) },
                { "b", () => new Cube(CubeColor.Blue) },
                { "y", () => new Cube(CubeColor.Yellow) },
                { "rand", cubeFactory.CreateRandom },
                { "vro", () => new Rocket(RocketOrientation.Vertical) },
                { "hro", () => new Rocket(RocketOrientation.Horizontal) },
                { "t", () => new Tnt() },
                { "s", () => new Stone() },
                { "v", () => new Vase() },
                { ChaliceBoxOrigin, () => new ChaliceBox() }
            };
        }

        public Board Build(LevelDefinition level)
        {
            var board = new Board(level.Width, level.Height);

            for (int i = 0; i < level.Cells.Count; i++)
            {
                var position = new GridPosition(i % level.Width, i / level.Width);
                string code = level.Cells[i];

                if (ChaliceBoxParts.TryGetValue(code, out GridPosition offset))
                {
                    if (!IsPartOfChaliceBox(board, position, offset))
                    {
                        throw new LevelFormatException($"Level {level.Number}: {code} at {position} has no matching {ChaliceBoxOrigin}.");
                    }

                    continue;
                }

                if (!_creators.TryGetValue(code, out Func<BoardItem> create))
                {
                    throw new LevelFormatException($"Level {level.Number}: unknown item '{code}' at {position}.");
                }

                PlaceItem(board, create(), position, level);
            }

            return board;
        }

        private static bool IsPartOfChaliceBox(Board board, GridPosition position, GridPosition offset)
        {
            return board[position] is ChaliceBox box && box.Origin + offset == position;
        }

        private static void PlaceItem(Board board, BoardItem item, GridPosition position, LevelDefinition level)
        {
            try
            {
                board.Place(item, position);
            }
            catch (InvalidOperationException exception)
            {
                throw new LevelFormatException($"Level {level.Number}: {exception.Message}");
            }
        }
    }
}