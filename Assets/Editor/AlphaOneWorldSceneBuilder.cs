using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lumbre.Game.Client;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Camera;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.Player;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Constants;
using Lumbre.Game.Domain.Inventory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Lumbre.Game.Editor
{
    internal static class AlphaOneWorldSceneBuilder
    {
        private const string InputActionsPath = "Assets/Game/Client/Input/PlayerInputActions.inputactions";

        private sealed class PortalSpec
        {
            public string id;
            public string scene;
            public string spawn;
            public string label;
            public Vector2Int cell;
        }

        private sealed class SceneSpec
        {
            public string id;
            public string displayName;
            public string climate;
            public int width;
            public int height;
            public string palette;
            public string[] enemyIds;
            public string bossId;
            public PortalSpec[] portals;
            public int npcCount;
        }

        public static string[] BuildAll(AlphaOneContentCatalog catalog)
        {
            var specs = CreateSpecs();
            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), ProjectConstants.AlphaOneSceneFolder));
            AssetDatabase.Refresh();
            BuildMainMenuScene();
            BuildCharacterSelectScene();
            var paths = new List<string>
            {
                ProjectConstants.BootstrapScenePath,
                ProjectConstants.VerticalSliceScenePath,
                ProjectConstants.MainMenuScenePath,
                ProjectConstants.CharacterSelectScenePath
            };

            foreach (var spec in specs)
            {
                var path = BuildWorldScene(spec, catalog);
                paths.Add(path);
            }

            ConfigureBuildSettings(paths);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return specs.Select(spec => spec.id).ToArray();
        }

        private static string BuildWorldScene(SceneSpec spec, AlphaOneContentCatalog catalog)
        {
            var path = ProjectConstants.AlphaOneSceneFolder + "/" + spec.id + ".unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sceneRoot = new GameObject("AlphaOne_" + spec.id);
            sceneRoot.AddComponent<GameSceneMarker>().Marker = "AlphaOneWorld";
            var sceneRuntime = sceneRoot.AddComponent<AlphaOneSceneRuntime>();
            sceneRuntime.Configure(spec.id, spec.displayName, spec.climate,
                new Vector2(spec.width, spec.height), Vector2.zero,
                spec.portals.Select(portal => new AlphaOneScenePortalDefinition
                {
                    portalId = portal.id,
                    destinationScene = portal.scene,
                    destinationSpawnId = portal.spawn,
                    label = portal.label
                }).ToArray());
            var composition = sceneRoot.AddComponent<AlphaOneWorldCompositionRoot>();
            composition.Configure(catalog);
            sceneRoot.AddComponent<H11WorldRuntime>();
            sceneRoot.AddComponent<AlphaOneWorldHud>();
            sceneRoot.AddComponent<AlphaOneDialogueController>();
            BuildEventSystem();

            var grid = BuildTilemapWorld(spec, sceneRoot.transform);
            var spawn = BuildSpawn(grid, spec, "PlayerSpawn_Default", new Vector2Int(spec.width / 2, spec.height / 2));
            BuildSpawn(grid, spec, "PlayerSpawn_FromPrevious", new Vector2Int(5, spec.height / 2));
            BuildSpawn(grid, spec, "PlayerSpawn_FromNext", new Vector2Int(spec.width - 6, spec.height / 2));
            var checkpoint = BuildCheckpoint(grid, spec, new Vector2Int(spec.width / 2, spec.height / 2 + 3));
            BuildPlayer(grid, spawn.transform);
            BuildCamera(grid, spec, sceneRoot.transform);
            BuildZoneTrigger(grid, spec, sceneRoot.transform);
            BuildDecorations(grid, spec, sceneRoot.transform);
            BuildLandmarks(grid, spec, sceneRoot.transform);
            BuildNpcs(grid, spec, catalog, sceneRoot.transform);
            BuildEnemies(grid, spec, catalog, sceneRoot.transform);
            BuildPortals(grid, spec, sceneRoot.transform);
            BuildResourceNodes(grid, spec, catalog, sceneRoot.transform);
            BuildChests(grid, spec, catalog, sceneRoot.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static GameObject BuildTilemapWorld(SceneSpec spec, Transform parent)
        {
            var gridObject = new GameObject("Grid_" + spec.id);
            gridObject.transform.SetParent(parent, false);
            gridObject.transform.position = new Vector3(-spec.width * 0.25f, -spec.height * 0.125f, 0f);
            var grid = gridObject.AddComponent<Grid>();
            grid.cellLayout = GridLayout.CellLayout.Isometric;
            grid.cellSize = new Vector3(1f, 0.5f, 1f);

            var ground = CreateTilemap(gridObject.transform, "Ground", 0);
            var groundTile = AlphaOneArtBuilder.GetTile(spec.palette);
            var pathTile = AlphaOneArtBuilder.GetTile("path");
            for (var y = 0; y < spec.height; y++)
            {
                for (var x = 0; x < spec.width; x++)
                {
                    ground.SetTile(new Vector3Int(x, y, 0), groundTile);
                    if (IsPathCell(spec, x, y))
                    {
                        ground.SetTile(new Vector3Int(x, y, 0), pathTile);
                    }
                }
            }

            var obstacles = CreateTilemap(gridObject.transform, "Obstacles", 5);
            var obstacleTile = AlphaOneArtBuilder.GetTile(spec.palette == "water" ? "stone" : "stone");
            for (var x = 0; x < spec.width; x++)
            {
                obstacles.SetTile(new Vector3Int(x, 0, 0), obstacleTile);
                obstacles.SetTile(new Vector3Int(x, spec.height - 1, 0), obstacleTile);
            }
            for (var y = 1; y < spec.height - 1; y++)
            {
                obstacles.SetTile(new Vector3Int(0, y, 0), obstacleTile);
                obstacles.SetTile(new Vector3Int(spec.width - 1, y, 0), obstacleTile);
            }
            for (var y = 8; y < spec.height - 8; y += 9)
            {
                for (var x = 7; x < spec.width - 7; x += 11)
                {
                    if (IsPathCell(spec, x, y) || IsPathCell(spec, x + 1, y))
                    {
                        continue;
                    }

                    obstacles.SetTile(new Vector3Int(x, y, 0), obstacleTile);
                    if (x + 1 < spec.width - 1)
                    {
                        obstacles.SetTile(new Vector3Int(x + 1, y, 0), obstacleTile);
                    }
                }
            }

            var collider = obstacles.gameObject.AddComponent<TilemapCollider2D>();
            var rigidbody = obstacles.gameObject.AddComponent<Rigidbody2D>();
            rigidbody.bodyType = RigidbodyType2D.Static;
            rigidbody.simulated = true;
            var composite = obstacles.gameObject.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Outlines;
            collider.usedByComposite = true;
            return gridObject;
        }

        private static Tilemap CreateTilemap(Transform parent, string name, int order)
        {
            var tilemapObject = new GameObject(name);
            tilemapObject.transform.SetParent(parent, false);
            tilemapObject.layer = ProjectLayers.WorldGround;
            var tilemap = tilemapObject.AddComponent<Tilemap>();
            var renderer = tilemapObject.AddComponent<TilemapRenderer>();
            renderer.sortOrder = TilemapRenderer.SortOrder.BottomLeft;
            renderer.sortingOrder = order;
            renderer.mode = TilemapRenderer.Mode.Individual;
            return tilemap;
        }

        private static bool IsPathCell(SceneSpec spec, int x, int y)
        {
            var centerY = spec.height / 2;
            if (Mathf.Abs(y - centerY) <= 1)
            {
                return true;
            }

            if (spec.id == "World_Bastion" && Mathf.Abs(x - spec.width / 2) <= 1)
            {
                return true;
            }

            return (x + y) % 23 == 0 && x > 3 && y > 3 && x < spec.width - 3 && y < spec.height - 3;
        }

        private static GameObject BuildSpawn(GameObject grid, SceneSpec spec, string name, Vector2Int cell)
        {
            var spawn = new GameObject(name);
            spawn.transform.SetParent(grid.transform, false);
            spawn.transform.position = CellPosition(grid, cell);
            spawn.layer = ProjectLayers.PlayerRespawn;
            return spawn;
        }

        private static GameObject BuildCheckpoint(GameObject grid, SceneSpec spec, Vector2Int cell)
        {
            var checkpoint = new GameObject("Respawn_Checkpoint");
            checkpoint.transform.SetParent(grid.transform, false);
            checkpoint.transform.position = CellPosition(grid, cell);
            checkpoint.layer = ProjectLayers.PlayerRespawn;
            var collider = checkpoint.AddComponent<CircleCollider2D>();
            collider.radius = 0.75f;
            collider.isTrigger = true;
            var actor = checkpoint.AddComponent<AlphaOneCheckpointActor>();
            actor.Configure(spec.id + ":checkpoint");
            AddSprite(checkpoint.transform, "checkpoint", new Color(1f, 0.65f, 0.2f), Color.white, 12, 0.9f);
            return checkpoint;
        }

        private static GameObject BuildPlayer(GameObject grid, Transform spawn)
        {
            var player = new GameObject("Player_AlphaOne");
            player.tag = "Player";
            player.layer = ProjectLayers.Player;
            player.transform.SetParent(grid.transform, false);
            player.transform.position = spawn.position;
            var body = player.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var collider = player.AddComponent<CircleCollider2D>();
            collider.radius = 0.24f;
            var input = player.AddComponent<H3PlayerInputReader>();
            input.ActionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            var controller = player.AddComponent<AlphaOnePlayerController>();
            controller.Configure(input, spawn, 3.2f);
            var health = player.AddComponent<H4CombatHealth>();
            health.ConfigureMaxHealth(160);
            var attacker = player.AddComponent<H4BasicAttacker>();
            attacker.Configure(25, 0.55f, "alpha-one-basic");
            var combat = player.AddComponent<H4PlayerCombatController>();
            combat.Configure(input, attacker, health, 1 << ProjectLayers.Enemy, 1.6f);
            var feedback = player.AddComponent<H4BAbilityFeedback>();
            var abilities = player.AddComponent<H4BPlayerAbilityController>();
            abilities.Configure(input, combat, health, feedback, 1 << ProjectLayers.Enemy);
            player.AddComponent<H10PlayerActionStateController>();
            player.AddComponent<AlphaOneInteractionController>();
            BuildPlayerVisual(player.transform);
            return player;
        }

        private static void BuildPlayerVisual(Transform parent)
        {
            var renderer = parent.gameObject.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 20;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var visual = parent.gameObject.AddComponent<AlphaOneClassVisual>();
            visual.Configure(
                AlphaOneArtBuilder.GetActorSprite("guardian", new Color(0.12f, 0.32f, 0.58f), new Color(0.95f, 0.58f, 0.16f)),
                AlphaOneArtBuilder.GetActorSprite("ranger", new Color(0.16f, 0.48f, 0.28f), new Color(0.92f, 0.8f, 0.28f)),
                AlphaOneArtBuilder.GetActorSprite("arcanist", new Color(0.32f, 0.18f, 0.62f), new Color(0.35f, 0.8f, 0.95f)),
                AlphaOneArtBuilder.GetActorSprite("stalker", new Color(0.2f, 0.2f, 0.3f), new Color(0.76f, 0.22f, 0.42f)),
                renderer);
        }

        private static void BuildCamera(GameObject grid, SceneSpec spec, Transform parent)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -20f);
            cameraObject.transform.SetParent(parent, false);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 8.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = BackgroundFor(spec.palette);
            AddComponentByTypeName(cameraObject, "Unity.Cinemachine.CinemachineBrain");

            var virtualCamera = new GameObject("CM_AlphaOneCamera");
            virtualCamera.transform.SetParent(parent, false);
            virtualCamera.transform.position = new Vector3(0f, 0f, -20f);
            AddComponentByTypeName(virtualCamera, "Unity.Cinemachine.CinemachineCamera");
            virtualCamera.AddComponent<H3CinemachineFollowTarget>();

            var bounds = new GameObject("CameraBounds");
            bounds.transform.SetParent(parent, false);
            var polygon = bounds.AddComponent<PolygonCollider2D>();
            var halfWidth = Mathf.Max(12f, spec.width * 0.25f);
            var halfHeight = Mathf.Max(8f, spec.height * 0.125f);
            polygon.points = new[]
            {
                new Vector2(-halfWidth, -halfHeight), new Vector2(-halfWidth, halfHeight),
                new Vector2(halfWidth, halfHeight), new Vector2(halfWidth, -halfHeight)
            };
            var confiner = AddComponentByTypeName(virtualCamera, "Unity.Cinemachine.CinemachineConfiner2D");
            SetProperty(confiner, "BoundingShape2D", polygon);
        }

        private static void BuildZoneTrigger(GameObject grid, SceneSpec spec, Transform parent)
        {
            var zone = new GameObject("Zone_" + spec.id);
            zone.transform.SetParent(parent, false);
            zone.transform.position = Vector3.zero;
            var collider = zone.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(spec.width * 0.35f, spec.height * 0.18f);
            collider.isTrigger = true;
            var trigger = zone.AddComponent<H11ZoneTrigger>();
            trigger.Configure(spec.id, UnityEngine.Object.FindFirstObjectByType<H11WorldRuntime>(), spec.displayName);
        }

        private static void BuildDecorations(GameObject grid, SceneSpec spec, Transform parent)
        {
            var decorationRoot = new GameObject("Decorations_" + spec.id);
            decorationRoot.transform.SetParent(parent, false);
            var props = new[] { "tree", "rock", "bush", "lamp", "barrel", "crystal", "ruin", "grave" };
            for (var index = 0; index < Mathf.Max(14, spec.width / 4); index++)
            {
                var cell = new Vector2Int(3 + (index * 13) % (spec.width - 6),
                    3 + (index * 17) % (spec.height - 6));
                if (IsPathCell(spec, cell.x, cell.y))
                {
                    continue;
                }

                var prop = new GameObject("Prop_" + props[index % props.Length] + "_" + index.ToString("00"));
                prop.transform.SetParent(decorationRoot.transform, false);
                prop.transform.position = CellPosition(grid, cell);
                AddSprite(prop.transform, props[index % props.Length],
                    PropColor(spec.palette, index), new Color(0.95f, 0.7f, 0.3f), 8, 0.7f + (index % 3) * 0.12f);
            }
        }

        private static void BuildLandmarks(GameObject grid, SceneSpec spec, Transform parent)
        {
            var root = new GameObject("Landmarks_" + spec.id);
            root.transform.SetParent(parent, false);
            if (spec.id == "World_Bastion")
            {
                AddLandmark(grid, root.transform, "Plaza_Fire", new Vector2Int(spec.width / 2, spec.height / 2 + 4),
                    "torch", new Color(0.45f, 0.13f, 0.06f), new Color(1f, 0.32f, 0.08f), 1.6f, "PLAZA DE LA BRASA");
                AddLandmark(grid, root.transform, "Herrería", new Vector2Int(15, 41), "ruin",
                    new Color(0.28f, 0.18f, 0.13f), new Color(1f, 0.42f, 0.15f), 1.15f, "HERRERÍA");
                AddLandmark(grid, root.transform, "Tienda", new Vector2Int(49, 15), "chest",
                    new Color(0.28f, 0.22f, 0.12f), new Color(0.95f, 0.76f, 0.28f), 1.05f, "TIENDA");
                AddLandmark(grid, root.transform, "Posada", new Vector2Int(49, 49), "ruin",
                    new Color(0.22f, 0.16f, 0.12f), new Color(0.5f, 0.78f, 0.9f), 1.1f, "POSADA");
                AddLandmark(grid, root.transform, "Guardia", new Vector2Int(16, 16), "lamp",
                    new Color(0.34f, 0.22f, 0.12f), new Color(1f, 0.75f, 0.28f), 0.95f, "GUARDIA");
                AddLandmark(grid, root.transform, "Enfermería", new Vector2Int(49, 41), "crystal",
                    new Color(0.2f, 0.7f, 0.82f), Color.white, 0.9f, "ENFERMERÍA");
                for (var i = 0; i < 6; i++)
                {
                    AddLandmark(grid, root.transform, "Fence_" + i, new Vector2Int(26 + i * 4, 18),
                        "barrel", new Color(0.34f, 0.19f, 0.1f), new Color(0.72f, 0.42f, 0.18f), 0.65f, null);
                }
            }
            else if (spec.id == "World_Forest" || spec.id == "World_DeepForest")
            {
                var deep = spec.id == "World_DeepForest";
                for (var i = 0; i < (deep ? 16 : 10); i++)
                {
                    var x = 8 + (i * 17) % (spec.width - 16);
                    var y = 8 + (i * 23) % (spec.height - 16);
                    var kind = deep ? (i % 3 == 0 ? "crystal" : "ruin") : (i % 2 == 0 ? "tree" : "bush");
                    AddLandmark(grid, root.transform, "Trail_" + i, new Vector2Int(x, y), kind,
                        deep ? new Color(0.16f, 0.25f, 0.32f) : new Color(0.14f, 0.42f, 0.2f),
                        deep ? new Color(0.42f, 0.85f, 0.96f) : new Color(0.8f, 0.68f, 0.25f),
                        deep ? 1.0f : 0.9f, null);
                }
            }
        }

        private static void AddLandmark(GameObject grid, Transform parent, string name, Vector2Int cell,
            string kind, Color main, Color accent, float scale, string label)
        {
            var landmark = new GameObject(name);
            landmark.transform.SetParent(parent, false);
            landmark.transform.position = CellPosition(grid, cell);
            AddSprite(landmark.transform, kind, main, accent, 11, scale);
            if (!string.IsNullOrWhiteSpace(label))
            {
                AddStaticWorldLabel(landmark.transform, label, new Color(0.96f, 0.82f, 0.45f));
            }
        }

        private static void BuildNpcs(GameObject grid, SceneSpec spec, AlphaOneContentCatalog catalog,
            Transform parent)
        {
            if (catalog?.npcs == null)
            {
                return;
            }

            var root = new GameObject("NPCs_" + spec.id);
            root.transform.SetParent(parent, false);
            var count = Mathf.Min(spec.npcCount, catalog.npcs.Length);
            for (var index = 0; index < count; index++)
            {
                var definition = catalog.npcs[index];
                var npc = new GameObject("NPC_" + definition.npcId);
                npc.transform.SetParent(root.transform, false);
                npc.transform.position = CellPosition(grid, new Vector2Int(5 + (index * 7) % (spec.width - 10),
                    5 + (index * 11) % (spec.height - 10)));
                npc.layer = ProjectLayers.Player;
                npc.AddComponent<CircleCollider2D>().radius = 0.2f;
                npc.GetComponent<CircleCollider2D>().isTrigger = true;
                var legacy = npc.AddComponent<H11NpcController>();
                legacy.Configure(definition, null, 2.25f);
                var actor = npc.AddComponent<AlphaOneNpcActor>();
                actor.Configure(definition, definition.role.ToString(),
                    definition.role == H11NpcRole.Merchant || definition.role == H11NpcRole.Blacksmith
                    || definition.role == H11NpcRole.Alchemist);
                AddSprite(npc.transform, "npc-" + index, NpcColor(index), Color.white, 18, 0.8f);
                AddStaticWorldLabel(npc.transform, definition.displayName, new Color(0.95f, 0.85f, 0.42f));
            }
        }

        private static void BuildEnemies(GameObject grid, SceneSpec spec, AlphaOneContentCatalog catalog,
            Transform parent)
        {
            if (catalog?.enemies == null)
            {
                return;
            }

            var root = new GameObject("Enemies_" + spec.id);
            root.transform.SetParent(parent, false);
            var enemyDefinitions = catalog.enemies.Where(definition => definition != null
                && !definition.isBoss && string.Equals(definition.zoneId, spec.id, StringComparison.OrdinalIgnoreCase)).ToList();
            if (enemyDefinitions.Count == 0)
            {
                enemyDefinitions = catalog.enemies.Where(definition => definition != null && !definition.isBoss).Take(4).ToList();
            }

            for (var index = 0; index < Mathf.Min(5, enemyDefinitions.Count); index++)
            {
                var cell = new Vector2Int(10 + (index * 13) % Mathf.Max(12, spec.width - 20),
                    9 + (index * 9) % Mathf.Max(12, spec.height - 18));
                BuildEnemy(grid, spec, enemyDefinitions[index], null, cell, root.transform, index);
            }

            if (!string.IsNullOrWhiteSpace(spec.bossId))
            {
                var boss = catalog.enemies.FirstOrDefault(definition => definition != null && definition.enemyId == spec.bossId);
                if (boss != null)
                {
                    BuildEnemy(grid, spec, boss, boss, new Vector2Int(spec.width / 2 + 5, spec.height / 2), root.transform, 10);
                }
            }
        }

        private static void BuildEnemy(GameObject grid, SceneSpec spec, H11EnemyDefinitionAsset definition,
            H11EnemyDefinitionAsset bossDefinition, Vector2Int cell, Transform parent, int index)
        {
            var enemy = new GameObject((bossDefinition == null ? "Enemy_" : "Boss_") + definition.enemyId);
            enemy.transform.SetParent(parent, false);
            enemy.transform.position = CellPosition(grid, cell);
            enemy.layer = ProjectLayers.Enemy;
            var body = enemy.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            var collider = enemy.AddComponent<CircleCollider2D>();
            collider.radius = bossDefinition == null ? 0.28f : 0.48f;
            var health = enemy.AddComponent<H4CombatHealth>();
            health.ConfigureMaxHealth(definition.maxHealth);
            var attacker = enemy.AddComponent<H4BasicAttacker>();
            attacker.Configure(definition.damage, definition.attackCooldown, definition.enemyId);
            var controller = enemy.AddComponent<H11EnemyController>();
            controller.Configure(definition, GameObject.FindWithTag("Player")?.transform, health, attacker);
            var bridge = enemy.AddComponent<H11EnemyEventBridge>();
            bridge.Configure(controller, UnityEngine.Object.FindFirstObjectByType<H11WorldRuntime>(), definition.lootTable);
            var alphaReward = enemy.AddComponent<AlphaOneEnemyRewardBridge>();
            alphaReward.Configure(controller, definition.lootTable);
            enemy.AddComponent<H4CombatFeedback>();
            var baseColor = bossDefinition == null ? EnemyColor(index) : new Color(0.75f, 0.14f, 0.22f);
            AddSprite(enemy.transform, definition.enemyId, baseColor,
                bossDefinition == null ? new Color(0.9f, 0.82f, 0.25f) : new Color(1f, 0.72f, 0.22f),
                bossDefinition == null ? 16 : 19, bossDefinition == null ? 0.9f : 1.6f);
            if (bossDefinition != null)
            {
                AddStaticWorldLabel(enemy.transform, definition.displayName, new Color(1f, 0.42f, 0.32f));
            }
        }

        private static void BuildPortals(GameObject grid, SceneSpec spec, Transform parent)
        {
            var root = new GameObject("Portals_" + spec.id);
            root.transform.SetParent(parent, false);
            foreach (var portalSpec in spec.portals)
            {
                var portal = new GameObject("Portal_" + portalSpec.id);
                portal.transform.SetParent(root.transform, false);
                portal.transform.position = CellPosition(grid, portalSpec.cell);
                var collider = portal.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(1.4f, 1.4f);
                collider.isTrigger = true;
                var actor = portal.AddComponent<AlphaOnePortal>();
                actor.Configure(portalSpec.id, portalSpec.scene, portalSpec.spawn, portalSpec.label);
                AddSprite(portal.transform, "portal", new Color(0.46f, 0.15f, 0.72f),
                    new Color(0.3f, 0.8f, 0.95f), 14, 1.1f);
            }
        }

        private static void BuildResourceNodes(GameObject grid, SceneSpec spec, AlphaOneContentCatalog catalog,
            Transform parent)
        {
            var root = new GameObject("Resources_" + spec.id);
            root.transform.SetParent(parent, false);
            var item = catalog?.items?.FirstOrDefault(asset => asset != null && asset.category == ItemCategory.Material);
            if (item == null)
            {
                return;
            }

            for (var index = 0; index < 3; index++)
            {
                var node = new GameObject("ResourceNode_" + index.ToString("00"));
                node.transform.SetParent(root.transform, false);
                node.transform.position = CellPosition(grid, new Vector2Int(8 + index * 7, 7 + index * 5));
                var collider = node.AddComponent<CircleCollider2D>();
                collider.radius = 0.9f;
                collider.isTrigger = true;
                var actor = node.AddComponent<AlphaOneResourceNode>();
                actor.Configure(item.itemId, 2, item.displayName);
                AddSprite(node.transform, index % 2 == 0 ? "crystal" : "tree",
                    index % 2 == 0 ? new Color(0.16f, 0.6f, 0.86f) : new Color(0.22f, 0.52f, 0.25f),
                    Color.white, 9, 0.8f);
            }
        }

        private static void BuildChests(GameObject grid, SceneSpec spec, AlphaOneContentCatalog catalog,
            Transform parent)
        {
            var root = new GameObject("Chests_" + spec.id);
            root.transform.SetParent(parent, false);
            var item = catalog?.items?.FirstOrDefault(asset => asset != null && asset.category == ItemCategory.Consumable);
            if (item == null)
            {
                return;
            }

            var chest = new GameObject("Chest_" + spec.id);
            chest.transform.SetParent(root.transform, false);
            chest.transform.position = CellPosition(grid, new Vector2Int(spec.width - 8, spec.height - 8));
            var collider = chest.AddComponent<CircleCollider2D>();
            collider.radius = 0.9f;
            collider.isTrigger = true;
            var actor = chest.AddComponent<AlphaOneChest>();
            actor.Configure(item.itemId, 1, spec.id == "World_Bastion" ? "Cofre de la plaza" : "Cofre de expedición");
            AddSprite(chest.transform, "chest", new Color(0.47f, 0.25f, 0.09f), new Color(1f, 0.68f, 0.18f), 10, 0.75f);
        }

        private static Vector3 CellPosition(GameObject grid, Vector2Int cell)
        {
            var map = grid.transform.Find("Ground")?.GetComponent<Tilemap>();
            return map == null ? grid.transform.position : map.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
        }

        private static void AddSprite(Transform parent, string kind, Color main, Color accent, int order,
            float scale)
        {
            var spriteObject = new GameObject("Visual_" + kind);
            spriteObject.transform.SetParent(parent, false);
            spriteObject.transform.localScale = Vector3.one * scale;
            var renderer = spriteObject.AddComponent<SpriteRenderer>();
            var actor = kind.StartsWith("npc-", StringComparison.OrdinalIgnoreCase)
                || kind.StartsWith("enemy_", StringComparison.OrdinalIgnoreCase)
                || kind.StartsWith("boss_", StringComparison.OrdinalIgnoreCase)
                || kind.Equals("guardian", StringComparison.OrdinalIgnoreCase)
                || kind.Equals("ranger", StringComparison.OrdinalIgnoreCase)
                || kind.Equals("arcanist", StringComparison.OrdinalIgnoreCase)
                || kind.Equals("stalker", StringComparison.OrdinalIgnoreCase);
            renderer.sprite = actor
                ? AlphaOneArtBuilder.GetActorSprite(kind, main, accent)
                : AlphaOneArtBuilder.GetPropSprite(kind, main, accent);
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static void AddStaticWorldLabel(Transform parent, string value, Color color)
        {
            var labelObject = new GameObject("NameLabel");
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            var text = labelObject.AddComponent<TextMesh>();
            text.text = value ?? string.Empty;
            text.fontSize = 32;
            text.characterSize = 0.045f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = color;
        }

        private static void BuildEventSystem()
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            AddComponentByTypeName(eventSystem, "UnityEngine.InputSystem.UI.InputSystemUIInputModule");
        }

        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("MainMenu");
            root.AddComponent<AlphaOneMainMenuController>();
            BuildEventSystem();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ProjectConstants.MainMenuScenePath);
        }

        private static void BuildCharacterSelectScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("CharacterSelect");
            root.AddComponent<AlphaOneCharacterSelectController>();
            BuildEventSystem();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ProjectConstants.CharacterSelectScenePath);
        }

        private static void ConfigureBuildSettings(List<string> paths)
        {
            EditorBuildSettings.scenes = paths.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
        }

        private static SceneSpec[] CreateSpecs()
        {
            return new[]
            {
                new SceneSpec { id = "World_Bastion", displayName = "Bastión de Brasa", climate = "Brasa", width = 64, height = 64, palette = "stone", npcCount = 12, enemyIds = Array.Empty<string>(), portals = new[]
                { new PortalSpec { id = "bastion-forest", scene = "World_Forest", spawn = "PlayerSpawn_FromPrevious", label = "Bosque Inicial", cell = new Vector2Int(62, 32) } } },
                new SceneSpec { id = "World_Forest", displayName = "Bosque Inicial", climate = "Verde", width = 96, height = 96, palette = "grass", npcCount = 4, bossId = "boss_matriarca_de_seda", portals = new[]
                { new PortalSpec { id = "forest-bastion", scene = "World_Bastion", spawn = "PlayerSpawn_FromNext", label = "Bastión de Brasa", cell = new Vector2Int(2, 48) }, new PortalSpec { id = "forest-deep", scene = "World_DeepForest", spawn = "PlayerSpawn_FromPrevious", label = "Bosque Profundo", cell = new Vector2Int(94, 48) }, new PortalSpec { id = "forest-mines", scene = "World_Mines", spawn = "PlayerSpawn_FromPrevious", label = "Minas Silenciosas", cell = new Vector2Int(48, 94) } } },
                new SceneSpec { id = "World_DeepForest", displayName = "Bosque Profundo", climate = "Raíces", width = 96, height = 96, palette = "grass", npcCount = 3, bossId = "boss_el_corazon_marchito", portals = new[]
                { new PortalSpec { id = "deep-forest", scene = "World_Forest", spawn = "PlayerSpawn_FromNext", label = "Bosque Inicial", cell = new Vector2Int(2, 48) }, new PortalSpec { id = "deep-road", scene = "World_Road", spawn = "PlayerSpawn_FromPrevious", label = "Camino de la Frontera", cell = new Vector2Int(94, 48) } } },
                new SceneSpec { id = "World_Road", displayName = "Camino de la Frontera", climate = "Viento", width = 80, height = 64, palette = "path", npcCount = 4, portals = new[]
                { new PortalSpec { id = "road-deep", scene = "World_DeepForest", spawn = "PlayerSpawn_FromNext", label = "Bosque Profundo", cell = new Vector2Int(2, 32) }, new PortalSpec { id = "road-swamp", scene = "World_Swamp", spawn = "PlayerSpawn_FromPrevious", label = "Pantano de Vela", cell = new Vector2Int(78, 32) }, new PortalSpec { id = "road-city", scene = "World_MainCity", spawn = "PlayerSpawn_FromPrevious", label = "Ciudad Principal", cell = new Vector2Int(40, 62) } } },
                new SceneSpec { id = "World_Swamp", displayName = "Pantano de Vela", climate = "Niebla", width = 80, height = 80, palette = "swamp", npcCount = 3, bossId = "boss_guardiana_del_pantano", portals = new[]
                { new PortalSpec { id = "swamp-road", scene = "World_Road", spawn = "PlayerSpawn_FromNext", label = "Camino de la Frontera", cell = new Vector2Int(2, 40) } } },
                new SceneSpec { id = "World_Mines", displayName = "Minas Silenciosas", climate = "Brasa", width = 80, height = 80, palette = "mine", npcCount = 3, bossId = "boss_titan_de_cristal", portals = new[]
                { new PortalSpec { id = "mines-forest", scene = "World_Forest", spawn = "PlayerSpawn_FromNext", label = "Bosque Inicial", cell = new Vector2Int(40, 2) }, new PortalSpec { id = "mines-caves", scene = "World_Caves", spawn = "PlayerSpawn_FromPrevious", label = "Cuevas del Nácar", cell = new Vector2Int(78, 40) } } },
                new SceneSpec { id = "World_Caves", displayName = "Cuevas del Nácar", climate = "Cristal", width = 96, height = 96, palette = "cave", npcCount = 2, bossId = "boss_el_resonante", portals = new[]
                { new PortalSpec { id = "caves-mines", scene = "World_Mines", spawn = "PlayerSpawn_FromNext", label = "Minas Silenciosas", cell = new Vector2Int(2, 48) }, new PortalSpec { id = "caves-temple", scene = "Dungeon_ResonantDepths", spawn = "PlayerSpawn_FromPrevious", label = "Profundidades Resonantes", cell = new Vector2Int(94, 48) } } },
                new SceneSpec { id = "World_Cemetery", displayName = "Cementerio", climate = "Sombra", width = 64, height = 64, palette = "graveyard", npcCount = 4, bossId = "boss_reina_de_los_muertos", portals = new[]
                { new PortalSpec { id = "cemetery-road", scene = "World_Road", spawn = "PlayerSpawn_FromNext", label = "Camino de la Frontera", cell = new Vector2Int(32, 2) }, new PortalSpec { id = "cemetery-crypt", scene = "Dungeon_ForgottenCrypt", spawn = "PlayerSpawn_FromPrevious", label = "Cripta Olvidada", cell = new Vector2Int(62, 32) } } },
                new SceneSpec { id = "World_Port", displayName = "Puerto de Mareas", climate = "Sal", width = 72, height = 72, palette = "water", npcCount = 7, portals = new[]
                { new PortalSpec { id = "port-city", scene = "World_MainCity", spawn = "PlayerSpawn_FromNext", label = "Ciudad Principal", cell = new Vector2Int(2, 36) } } },
                new SceneSpec { id = "World_MainCity", displayName = "Ciudad Principal", climate = "Aurora", width = 96, height = 96, palette = "stone", npcCount = 14, portals = new[]
                { new PortalSpec { id = "city-road", scene = "World_Road", spawn = "PlayerSpawn_FromNext", label = "Camino de la Frontera", cell = new Vector2Int(48, 2) }, new PortalSpec { id = "city-port", scene = "World_Port", spawn = "PlayerSpawn_FromNext", label = "Puerto de Mareas", cell = new Vector2Int(94, 48) }, new PortalSpec { id = "city-arena", scene = "World_Arena", spawn = "PlayerSpawn_FromPrevious", label = "Arena", cell = new Vector2Int(48, 94) } } },
                new SceneSpec { id = "World_Fortress", displayName = "Fortaleza de Ceniza", climate = "Ceniza", width = 80, height = 80, palette = "fortress", npcCount = 6, bossId = "boss_rey_de_la_fortaleza", portals = new[]
                { new PortalSpec { id = "fortress-road", scene = "World_Road", spawn = "PlayerSpawn_FromNext", label = "Camino de la Frontera", cell = new Vector2Int(2, 40) }, new PortalSpec { id = "fortress-temple", scene = "Dungeon_NacreTemple", spawn = "PlayerSpawn_FromPrevious", label = "Templo de Nácar", cell = new Vector2Int(78, 40) } } },
                new SceneSpec { id = "World_Arena", displayName = "Arena de la Brasa", climate = "Público", width = 64, height = 64, palette = "stone", npcCount = 5, portals = new[]
                { new PortalSpec { id = "arena-city", scene = "World_MainCity", spawn = "PlayerSpawn_FromNext", label = "Ciudad Principal", cell = new Vector2Int(2, 32) } } },
                new SceneSpec { id = "Dungeon_ResonantDepths", displayName = "Profundidades Resonantes", climate = "Resonancia", width = 72, height = 72, palette = "crystal", npcCount = 0, bossId = "boss_el_resonante", portals = new[]
                { new PortalSpec { id = "depths-caves", scene = "World_Caves", spawn = "PlayerSpawn_FromNext", label = "Cuevas del Nácar", cell = new Vector2Int(2, 36) } } },
                new SceneSpec { id = "Dungeon_ForgottenCrypt", displayName = "Cripta Olvidada", climate = "Silencio", width = 64, height = 64, palette = "graveyard", npcCount = 0, bossId = "boss_reina_de_los_muertos", portals = new[]
                { new PortalSpec { id = "crypt-cemetery", scene = "World_Cemetery", spawn = "PlayerSpawn_FromNext", label = "Cementerio", cell = new Vector2Int(2, 32) } } },
                new SceneSpec { id = "Dungeon_NacreTemple", displayName = "Templo de Nácar", climate = "Aurora", width = 96, height = 96, palette = "crystal", npcCount = 1, bossId = "boss_soberano_de_nacar", portals = new[]
                { new PortalSpec { id = "temple-fortress", scene = "World_Fortress", spawn = "PlayerSpawn_FromNext", label = "Fortaleza de Ceniza", cell = new Vector2Int(2, 48) } } }
            };
        }

        private static Color BackgroundFor(string palette)
        {
            switch (palette)
            {
                case "water": return new Color(0.03f, 0.14f, 0.22f);
                case "grass": return new Color(0.06f, 0.18f, 0.1f);
                case "swamp": return new Color(0.09f, 0.14f, 0.09f);
                case "mine": return new Color(0.11f, 0.075f, 0.05f);
                case "cave": return new Color(0.045f, 0.06f, 0.1f);
                case "crystal": return new Color(0.04f, 0.12f, 0.18f);
                case "graveyard": return new Color(0.06f, 0.05f, 0.1f);
                case "fortress": return new Color(0.12f, 0.045f, 0.04f);
                case "stone": return new Color(0.14f, 0.09f, 0.06f);
                default: return new Color(0.08f, 0.1f, 0.13f);
            }
        }

        private static Color PropColor(string palette, int index)
        {
            if (palette == "grass") return index % 2 == 0 ? new Color(0.16f, 0.48f, 0.2f) : new Color(0.32f, 0.25f, 0.14f);
            if (palette == "water" || palette == "crystal") return new Color(0.15f, 0.48f, 0.64f);
            if (palette == "graveyard") return new Color(0.28f, 0.27f, 0.34f);
            return index % 2 == 0 ? new Color(0.44f, 0.25f, 0.12f) : new Color(0.32f, 0.36f, 0.4f);
        }

        private static Color NpcColor(int index)
        {
            return new[] { new Color(0.14f, 0.4f, 0.66f), new Color(0.66f, 0.24f, 0.16f),
                new Color(0.68f, 0.52f, 0.13f), new Color(0.2f, 0.56f, 0.32f),
                new Color(0.5f, 0.22f, 0.55f), new Color(0.72f, 0.34f, 0.12f) }[index % 6];
        }

        private static Color EnemyColor(int index)
        {
            return new[] { new Color(0.62f, 0.22f, 0.18f), new Color(0.3f, 0.56f, 0.24f),
                new Color(0.48f, 0.22f, 0.6f), new Color(0.15f, 0.45f, 0.62f),
                new Color(0.68f, 0.45f, 0.14f) }[index % 5];
        }

        private static Component AddComponentByTypeName(GameObject gameObject, string fullTypeName)
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType(fullTypeName, false))
                .FirstOrDefault(candidate => candidate != null);
            if (type == null)
            {
                throw new InvalidOperationException("Missing Unity package type: " + fullTypeName);
            }

            return gameObject.AddComponent(type);
        }

        private static void SetProperty(Component component, string propertyName, object value)
        {
            if (component == null)
            {
                return;
            }

            var property = component.GetType().GetProperty(propertyName);
            if (property != null && property.CanWrite)
            {
                property.SetValue(component, value);
            }
        }
    }
}
