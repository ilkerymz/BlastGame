using Blast.Core;
using Blast.Game;
using UnityEditor;
using UnityEngine;

namespace Blast.EditorTools
{
    /// <summary>Menu item that sets the persisted level. It uses the same classes as the game to read and save.</summary>
    public sealed class LevelProgressWindow : EditorWindow
    {
        private PlayerProgress _progress;
        private int _levelCount;
        private int _level;

        [MenuItem("Blast/Set Last Played Level...")]
        private static void Open()
        {
            GetWindow<LevelProgressWindow>(true, "Set Last Played Level").minSize = new Vector2(320f, 110f);
        }

        // Also runs after a script reload, so the window survives a recompile.
        private void OnEnable()
        {
            var services = new GameServices();
            _progress = services.Progress;
            _levelCount = services.Levels.LevelCount;
            _level = _progress.CurrentLevel;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Saved level", Describe(_progress.CurrentLevel));

            // One more than the last level is the "Finished" state.
            _level = EditorGUILayout.IntSlider("New level", _level, 1, _levelCount + 1);
            EditorGUILayout.LabelField(" ", Describe(_level));

            if (GUILayout.Button("Save"))
            {
                _progress.SetLevel(_level);
            }
        }

        private string Describe(int level) => level > _levelCount ? "Finished" : $"Level {level}";
    }
}