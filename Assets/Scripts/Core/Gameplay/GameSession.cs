using System.Collections.Generic;

namespace Blast.Core
{
    /// <summary>
    /// One attempt at a level and the entry point of the core. A tap is resolved completely and instantly;
    /// the returned steps describe what happened, in order, for the presentation to animate.
    /// </summary>
    public sealed class GameSession
    {
        private readonly CubeFactory _cubeFactory;
        private readonly IRandom _random;
        private readonly SourceIdGenerator _sourceIds = new SourceIdGenerator();

        public Board Board { get; }
        public GoalTracker Goals { get; }
        public int MovesLeft { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;

        public GameSession(LevelDefinition level, IRandom random)
        {
            _random = random;
            _cubeFactory = new CubeFactory(random);
            Board = new BoardBuilder(_cubeFactory).Build(level);
            Goals = new GoalTracker(Board);
            MovesLeft = level.MoveCount;

            if (!Shuffler.HasValidTap(Board))
            {
                Shuffler.TryShuffle(Board, _random, out _);
            }
        }

        public IReadOnlyList<ITurnStep> Tap(GridPosition position)
        {
            var steps = new List<ITurnStep>();

            if (State != GameState.Playing)
            {
                return steps;
            }

            IDamageStep action = ResolveAction(Board[position]);

            if (action == null)
            {
                return steps;
            }

            MovesLeft--;
            Goals.Collect(action.Hits);
            steps.Add(action);
            steps.Add(new FallStep(Gravity.Settle(Board, _cubeFactory.CreateRandom)));

            UpdateState(steps);
            return steps;
        }

        private IDamageStep ResolveAction(BoardItem tapped)
        {
            switch (tapped)
            {
                case Cube cube:
                    return CubeBlaster.TryBlast(Board, cube, _sourceIds.Next(), _random);
                case SpecialItem special:
                    return ExplosionChain.Run(Board, special, _sourceIds);
                default:
                    return null;
            }
        }

        private void UpdateState(List<ITurnStep> steps)
        {
            if (Goals.IsCompleted)
            {
                State = GameState.Won;
            }
            else if (MovesLeft == 0)
            {
                State = GameState.Lost;
            }
            else if (!Shuffler.HasValidTap(Board))
            {
                if (Shuffler.TryShuffle(Board, _random, out List<ItemMove> moves))
                {
                    steps.Add(new ShuffleStep(moves));
                }
                else
                {
                    State = GameState.Lost;
                }
            }
        }
    }
}