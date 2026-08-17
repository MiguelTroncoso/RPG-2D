using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Lumbre.Game.Tests
{
    public sealed class AlphaOneContentEditModeTests
    {
        [Test]
        public void AlphaOneCatalogContainsProductionContentCounts()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
                "Assets/Game/Config/AlphaOne/AlphaOneContentCatalog.asset");
            Assert.IsNotNull(catalog);
            Assert.AreEqual(150, AssetDatabase.FindAssets("t:H11ItemDefinitionAsset", new[] { "Assets/Game/Config/AlphaOne/Items" }).Length);
            Assert.AreEqual(30, AssetDatabase.FindAssets("t:H11MissionDefinitionAsset", new[] { "Assets/Game/Config/AlphaOne/Missions" }).Count(guid =>
                AssetDatabase.GUIDToAssetPath(guid).Contains("main-")));
            Assert.AreEqual(30, AssetDatabase.FindAssets("t:Alpha09CraftingRecipeAsset", new[] { "Assets/Game/Config/AlphaOne/Recipes" }).Length);
        }

        [Test]
        public void AlphaOneSceneSetAndPrefabVocabularyExist()
        {
            var scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Game/Scenes/AlphaOne" });
            var prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Game/AlphaOne/Prefabs" });
            Assert.AreEqual(15, scenes.Length);
            Assert.GreaterOrEqual(prefabs.Length, 11);
            Assert.IsTrue(File.Exists("Assets/Game/Scenes/MainMenu.unity"));
            Assert.IsTrue(File.Exists("Assets/Game/Scenes/CharacterSelect.unity"));
        }
    }
}
