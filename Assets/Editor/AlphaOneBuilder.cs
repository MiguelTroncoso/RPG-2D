using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Domain.Constants;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lumbre.Game.Editor
{
    public static class AlphaOneBuilder
    {
        public const string AndroidOutput = "Builds/Android/LumbreDeNacar-v1.0.1-Alpha.apk";

        [MenuItem("Lumbre/Alpha 1.0/Build Production Rebuild")]
        public static void Build()
        {
            AlphaOneArtBuilder.EnsureFolders();
            var catalog = AlphaOneContentBuilder.Build();
            AlphaOneWorldSceneBuilder.BuildAll(catalog);
            AlphaOnePrefabBuilder.Build(catalog);
            Validate();
            Debug.Log("AlphaOne Build complete: scenes=17, catalog=150 items/90 missions/30 NPC/33 enemies");
        }

        [MenuItem("Lumbre/Alpha 1.0/Validate Production Rebuild")]
        public static void Validate()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AlphaOneContentCatalog>(
                "Assets/Game/Config/AlphaOne/AlphaOneContentCatalog.asset");
            if (catalog == null)
            {
                throw new InvalidOperationException("AlphaOne content catalog is missing.");
            }

            AssertCount(catalog.items, 150, "items");
            AssertCount(catalog.mainMissions, 30, "main missions");
            AssertCount(catalog.sideMissions, 40, "side missions");
            AssertCount(catalog.repeatableMissions, 20, "repeatable missions");
            AssertCount(catalog.npcs, 30, "NPC definitions");
            AssertCount(catalog.enemies, 33, "enemy and boss definitions");
            AssertCount(catalog.recipes, 30, "craft recipes");

            var scenePaths = AlphaOneScenePaths();
            foreach (var path in scenePaths)
            {
                if (!File.Exists(path))
                {
                    throw new InvalidOperationException("AlphaOne scene missing: " + path);
                }

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                AndroidSerializationGuard.ValidateScene(path);
                if (path.Contains("World_") || path.Contains("Dungeon_"))
                {
                    ValidateWorldScene(scene, path);
                }
            }

            var prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Game/AlphaOne/Prefabs" });
            if (prefabs.Length < 11)
            {
                throw new InvalidOperationException("AlphaOne reusable prefab set is incomplete: " + prefabs.Length);
            }

            Debug.Log($"AlphaOne Validate passed: scenes={scenePaths.Count}, items={catalog.items.Length}, "
                + $"main={catalog.mainMissions.Length}, side={catalog.sideMissions.Length}, repeatable={catalog.repeatableMissions.Length}, "
                + $"npcs={catalog.npcs.Length}, enemies={catalog.enemies.Length}, recipes={catalog.recipes.Length}, prefabs={prefabs.Length}");
        }

        [MenuItem("Lumbre/Alpha 1.0/Build Android Development")]
        public static void BuildAndroidDevelopment()
        {
            Build();
            Validate();
            Directory.CreateDirectory("Builds/Android");
            PlayerSettings.bundleVersion = "1.0.1 Alpha";
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
                .Select(scene => scene.path).ToArray();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = AndroidOutput,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging | BuildOptions.CleanBuildCache
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("AlphaOne Android build failed: " + report.summary.result);
            }

            Debug.Log($"AlphaOne Android build complete: {AndroidOutput}, bytes={new FileInfo(AndroidOutput).Length}");
        }

        public static IReadOnlyList<string> AlphaOneScenePaths()
        {
            var paths = new List<string>
            {
                ProjectConstants.MainMenuScenePath,
                ProjectConstants.CharacterSelectScenePath
            };
            paths.AddRange(AssetDatabase.FindAssets("t:Scene", new[] { ProjectConstants.AlphaOneSceneFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => path, StringComparer.Ordinal));
            return paths;
        }

        private static void ValidateWorldScene(Scene scene, string path)
        {
            if (!scene.IsValid() || !scene.isLoaded)
            {
                throw new InvalidOperationException("Could not load AlphaOne scene: " + path);
            }

            if (GameObject.Find("Grid_" + Path.GetFileNameWithoutExtension(path)) == null)
            {
                throw new InvalidOperationException("Tilemap Grid missing in " + path);
            }

            if (GameObject.FindWithTag("Player") == null)
            {
                throw new InvalidOperationException("Player missing in " + path);
            }

            if (UnityEngine.Object.FindFirstObjectByType<AlphaOneSceneRuntime>() == null
                || UnityEngine.Object.FindFirstObjectByType<AlphaOneWorldHud>() == null)
            {
                throw new InvalidOperationException("Composition or HUD missing in " + path);
            }
        }

        private static void AssertCount<T>(T[] values, int expected, string label)
        {
            if (values == null || values.Length != expected || values.Any(value => value == null))
            {
                throw new InvalidOperationException($"AlphaOne {label} expected {expected}, found {values?.Length ?? 0}.");
            }
        }
    }
}
