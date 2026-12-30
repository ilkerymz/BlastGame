using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    public sealed class PlayerPrefsProgressStorage : IProgressStorage
    {
        private const string LevelKey = "blast.current_level";

        public int LoadLevelNumber(int defaultValue) => PlayerPrefs.GetInt(LevelKey, defaultValue);

        public void SaveLevelNumber(int levelNumber)
        {
            PlayerPrefs.SetInt(LevelKey, levelNumber);

            PlayerPrefs.Save();
        }
    }
}