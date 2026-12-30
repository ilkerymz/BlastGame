using System;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Reads the level files in Resources/Levels. A new level only needs a new file in that folder.
    /// </summary>
    public sealed class ResourcesLevelRepository : ILevelRepository
    {
        private const string Folder = "Levels";

        private readonly Dictionary<int, LevelDefinition> _levels = new Dictionary<int, LevelDefinition>();

        public int LevelCount => _levels.Count;

        public ResourcesLevelRepository()
        {
            foreach (TextAsset asset in Resources.LoadAll<TextAsset>(Folder))
            {
                LevelDefinition level = JsonUtility.FromJson<LevelFile>(asset.text).ToDefinition();

                if (_levels.ContainsKey(level.Number))
                {
                    throw new LevelFormatException($"{asset.name}: level {level.Number} is defined twice.");
                }

                _levels.Add(level.Number, level);
            }
        }

        public LevelDefinition GetLevel(int levelNumber) => _levels[levelNumber];

        /// <summary>Mirrors the JSON file; JsonUtility needs public fields with exactly these names.</summary>
        [Serializable]
        private sealed class LevelFile
        {
            public int level_number;
            public int grid_width;
            public int grid_height;
            public int move_count;
            public string[] grid;

            public LevelDefinition ToDefinition()
            {
                return new LevelDefinition(level_number, grid_width, grid_height, move_count, grid);
            }
        }
    }
}