using Blast.Core;

namespace Blast.Game
{
    /// <summary>
    /// The one place that chooses the implementation of the data sources. Scene controllers and editor tools
    /// create it and hand its parts to the objects that need them (manual dependency injection).
    /// </summary>
    public sealed class GameServices
    {
        public ILevelRepository Levels { get; }
        public PlayerProgress Progress { get; }

        public GameServices()
        {
            Levels = new ResourcesLevelRepository();
            Progress = new PlayerProgress(new PlayerPrefsProgressStorage(), Levels.LevelCount);
        }
    }
}