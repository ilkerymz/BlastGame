using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Blast.EditorTools
{
    /// <summary>
    /// Import rules of everything in Assets/Art. Having them in code means that a new sprite gets the right
    /// size, pivot and borders without touching the inspector.
    /// </summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/Art/";

        // A 142 pixel wide cube is exactly one unit, and one unit is one cell.
        private const float PixelsPerCell = 142f;

        // The cube art is 142x162: 20 pixels stick out above the cell. The pivot is the center of the cell.
        private static readonly Vector2 TallPivot = new Vector2(0.5f, 71f / 162f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        private static readonly Dictionary<string, float> PixelsPerUnitOverrides = new Dictionary<string, float>
        {
            { "ChaliceBoxBg", 150f },    // 300 pixels = 2 cells
            { "ChaliceBoxDoors", 150f },
            { "Chalice", 155f },
            { "grid_background", 100f }
        };

        // Left, bottom, right, top. The button art is the left half of the button, so it has no right border.
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "grid_background", new Vector4(30f, 30f, 30f, 30f) },
            { "button", new Vector4(70f, 100f, 0f, 100f) },
            { "button_frame", new Vector4(70f, 100f, 0f, 100f) }
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder))
            {
                return;
            }

            string spriteName = Path.GetFileNameWithoutExtension(assetPath);
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spritePixelsPerUnit = PixelsPerUnitOverrides.TryGetValue(spriteName, out float value) ? value : PixelsPerCell;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = IsTall(spriteName) ? TallPivot : Center;
            settings.spriteMeshType = SpriteMeshType.FullRect; // required by sliced sprites
            settings.spriteBorder = Borders.TryGetValue(spriteName, out Vector4 border) ? border : Vector4.zero;
            importer.SetTextureSettings(settings);
        }

        private bool IsTall(string spriteName)
        {
            bool isCube = assetPath.StartsWith(ArtFolder + "Cubes/") && !assetPath.Contains("/Particles/");
            return isCube || spriteName == "stone" || spriteName == "vase_01" || spriteName == "vase_02";
        }
    }
}