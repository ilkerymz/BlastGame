using System;

namespace Blast.Core
{
    /// <summary>
    /// The level the player is at. After the last level it becomes LevelCount + 1, which means "finished".
    /// </summary>
    public sealed class PlayerProgress
    {
        private const int FirstLevel = 1;

        private readonly IProgressStorage _storage;
        private readonly int _levelCount;

        public int CurrentLevel => Clamp(_storage.LoadLevelNumber(FirstLevel));
        public bool IsFinished => CurrentLevel > _levelCount;

        public PlayerProgress(IProgressStorage storage, int levelCount)
        {
            _storage = storage;
            _levelCount = levelCount;
        }

        public void SetLevel(int levelNumber) => _storage.SaveLevelNumber(Clamp(levelNumber));

        public void CompleteCurrentLevel() => SetLevel(CurrentLevel + 1);

        private int Clamp(int levelNumber) => Math.Max(FirstLevel, Math.Min(levelNumber, _levelCount + 1));
    }
}