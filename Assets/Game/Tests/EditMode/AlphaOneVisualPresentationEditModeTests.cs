using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.Tilemaps;

namespace Lumbre.Game.Tests
{
    public sealed class AlphaOneVisualPresentationEditModeTests
    {
        [Test]
        public void GeneratedTilesUseRealSingleSprites()
        {
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(
                "Assets/Game/AlphaOne/Art/Generated/Tiles/tile-stone.asset");
            Assert.IsNotNull(tile);
            Assert.IsNotNull(tile.sprite);

            var importer = AssetImporter.GetAtPath(
                "Assets/Game/AlphaOne/Art/Generated/Tiles/tile-stone.png") as TextureImporter;
            Assert.IsNotNull(importer);
            Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode);
        }

        [Test]
        public void VisualVocabularyContainsClassesActorsAndWorldScenes()
        {
            Assert.GreaterOrEqual(AssetDatabase.FindAssets("t:Sprite",
                new[] { "Assets/Game/AlphaOne/Art/Generated/Actors" }).Length, 8);
            Assert.GreaterOrEqual(AssetDatabase.FindAssets("t:Sprite",
                new[] { "Assets/Game/AlphaOne/Art/Generated/Props" }).Length, 12);
            Assert.IsTrue(File.ReadAllText("Assets/Game/Scenes/AlphaOne/World_Bastion.unity")
                .Contains("Landmarks_World_Bastion"));
            Assert.IsFalse(File.ReadAllText("Assets/Game/AlphaOne/Art/Generated/Tiles/tile-stone.asset")
                .Contains("m_Sprite: {fileID: 0}"));
        }
    }
}
