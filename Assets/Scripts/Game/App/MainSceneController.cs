using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blast.Game
{
    /// <summary>Entry point of the MainScene.</summary>
    public sealed class MainSceneController : MonoBehaviour
    {
        [SerializeField] private LevelButton levelButton;

        private void Start()
        {
            Application.targetFrameRate = 60;

            var services = new GameServices();
            levelButton.Show(services.Progress.CurrentLevel, services.Progress.IsFinished);
            levelButton.Clicked += () => SceneManager.LoadScene(SceneNames.Level);
        }
    }
}