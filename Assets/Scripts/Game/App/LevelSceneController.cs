using System.Collections;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blast.Game
{
    /// <summary>
    /// Entry point of the LevelScene. Connects the core with the presentation: taps go in, steps come out
    /// and are played.
    /// </summary>
    public sealed class LevelSceneController : MonoBehaviour
    {
        [SerializeField] private BoardView board;
        [SerializeField] private BoardInput input;
        [SerializeField] private TurnPlayer turnPlayer;
        [SerializeField] private HudView hud;
        [SerializeField] private FailPopup failPopup;
        [SerializeField] private CelebrationView celebration;

        private GameServices _services;
        private GameSession _session;
        private bool _isPlayingTurn;

        private void Start()
        {
            _services = new GameServices();

            if (_services.Progress.IsFinished)
            {
                LoadMainScene();
                return;
            }

            LevelDefinition level = _services.Levels.GetLevel(_services.Progress.CurrentLevel);
            _session = new GameSession(level, new SystemRandom());

            board.Build(_session.Board);
            board.ShowHints(HintFinder.FindHints(_session.Board));
            hud.Show(_session.Goals.Remaining, _session.MovesLeft);

            input.CellTapped += OnCellTapped;
            turnPlayer.GoalCollected += hud.CollectGoal;
            celebration.Continued += LoadMainScene;
            failPopup.CloseClicked += LoadMainScene;
            failPopup.TryAgainClicked += () => SceneManager.LoadScene(SceneNames.Level);
        }

        private void OnCellTapped(GridPosition cell)
        {
            if (_isPlayingTurn)
            {
                return;
            }

            IReadOnlyList<ITurnStep> steps = _session.Tap(cell);

            if (steps.Count == 0)
            {
                return;
            }

            if (_session.State == GameState.Won)
            {
                _services.Progress.CompleteCurrentLevel();
            }

            StartCoroutine(PlayTurn(steps));
        }

        private IEnumerator PlayTurn(IReadOnlyList<ITurnStep> steps)
        {
            _isPlayingTurn = true;
            hud.SetMoves(_session.MovesLeft);

            yield return turnPlayer.Play(steps);

            while (_session.State != GameState.Playing && hud.IsCollecting)
            {
                yield return null;
            }

            board.ShowHints(HintFinder.FindHints(_session.Board));
            _isPlayingTurn = false;

            if (_session.State == GameState.Won)
            {
                celebration.Show();
            }
            else if (_session.State == GameState.Lost)
            {
                failPopup.Show(_services.Progress.CurrentLevel, _session.Goals.Remaining);
            }
        }

        private static void LoadMainScene() => SceneManager.LoadScene(SceneNames.Main);
    }
}