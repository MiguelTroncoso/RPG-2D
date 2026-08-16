using System;
using System.Collections.Generic;
using System.IO;
using Lumbre.Game.Client;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.UI;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Constants;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Navigation;
using Lumbre.Game.Domain.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Lumbre.Game.Editor
{
    public static class Alpha09WorldBuilder
    {
        private const string ScenePath = ProjectConstants.VerticalSliceScenePath;
        private const string Root = "Assets/Game/Config/Alpha09";
        private const string ItemsRoot = Root + "/Items";
        private const string MissionsRoot = Root + "/Missions";
        private const string NpcRoot = Root + "/NPC";
        private const string EnemiesRoot = Root + "/Enemies";
        private const string LootRoot = Root + "/Loot";
        private const string RecipesRoot = Root + "/Recipes";
        private const string CharacterSpritePath =
            "Assets/Game/Presentation/Art/Characters/mordeluz.png";
        private const string BossSpritePath =
            "Assets/Game/Presentation/Art/Characters/mordeluz-resonante.png";
        private const string NaraSpritePath =
            "Assets/Game/Presentation/Art/Characters/nara-velaquieta.png";

        public const string AndroidOutput = "Builds/Android/LumbreDeNacar-v0.9.1-Alpha.apk";

        public static void Build()
        {
            Sprint2WorldBuilder.Build();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EnsureDirectories();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            var generated = BuildGeneratedAssets();
            var worldObject = FindOrCreate("H11_WorldRuntime");
            var world = GetOrAdd<H11WorldRuntime>(worldObject);
            world.ConfigureInventory(40, 75);
            world.ConfigureStartingItems("alpha-item-011", "alpha-item-011", "alpha-item-012", "alpha-item-013",
                "alpha-item-014", "alpha-item-015", "blue-crystal", "minor-potion");
            world.Configure(
                GameObject.Find("H5_MissionRuntime")?.GetComponent<Lumbre.Game.Client.Missions.H5MissionRuntime>(),
                generated.Missions,
                generated.Items);

            BuildAlphaNpcs(world, generated);
            var alphaRuntimeObject = FindOrCreate("Alpha09_WorldRuntime");
            var alphaRuntime = GetOrAdd<Alpha09WorldRuntime>(alphaRuntimeObject);
            alphaRuntime.Configure(world, generated.Recipes);
            BuildAlphaZones(world, alphaRuntime);
            BuildCheckpoints(alphaRuntime);
            BuildAlphaEnemies(world, generated);
            BuildAlphaHud(alphaRuntime, generated.Recipes);
            BuildRespawnPoolFromScene();

            var marker = GameObject.Find("H2_Greybox")?.GetComponent<GameSceneMarker>();
            if (marker != null)
            {
                marker.Marker = "Alpha09_Complete";
            }

            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        public static void Validate()
        {
            Sprint2WorldBuilder.Validate();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (GameObject.Find("Alpha09_WorldRuntime")?.GetComponent<Alpha09WorldRuntime>() == null)
            {
                throw new InvalidOperationException("Alpha 0.9 world runtime is missing.");
            }

            var npcCount = UnityEngine.Object.FindObjectsByType<H11NpcController>(FindObjectsSortMode.None).Length;
            if (npcCount < 14)
            {
                throw new InvalidOperationException("Alpha 0.9 requires at least 14 NPCs, found " + npcCount + ".");
            }

            var enemyCount = UnityEngine.Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None).Length;
            if (enemyCount < 20)
            {
                throw new InvalidOperationException("Alpha 0.9 requires at least 20 scalable enemies, found " + enemyCount + ".");
            }

            var miniBossCount = 0;
            var bossCount = 0;
            foreach (var enemy in UnityEngine.Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None))
            {
                if (enemy.Definition == null)
                {
                    continue;
                }

                if (enemy.Definition.isBoss)
                {
                    bossCount++;
                }

                if (enemy.Definition.combatantKind == CombatantKind.MiniBoss)
                {
                    miniBossCount++;
                }
            }

            if (miniBossCount < 3 || bossCount < 3)
            {
                throw new InvalidOperationException("Alpha 0.9 bosses are incomplete: miniBosses="
                    + miniBossCount + ", bosses=" + bossCount + ".");
            }

            var zoneCount = UnityEngine.Object.FindObjectsByType<H11ZoneTrigger>(FindObjectsSortMode.None).Length;
            if (zoneCount < 14)
            {
                throw new InvalidOperationException("Alpha 0.9 requires at least 14 zones, found " + zoneCount + ".");
            }

            var areaCount = UnityEngine.Object.FindObjectsByType<Alpha09ZoneArea>(FindObjectsSortMode.None).Length;
            if (areaCount < 14)
            {
                throw new InvalidOperationException("Alpha 0.9 zone areas are incomplete: " + areaCount + ".");
            }

            var checkpointCount = UnityEngine.Object.FindObjectsByType<Alpha09Checkpoint>(FindObjectsSortMode.None).Length;
            if (checkpointCount < 6)
            {
                throw new InvalidOperationException("Alpha 0.9 checkpoints are incomplete: " + checkpointCount + ".");
            }

            AssertAssetCount<H11ItemDefinitionAsset>("t:H11ItemDefinitionAsset", Root, 100);
            AssertAssetCount<H11MissionDefinitionAsset>("t:H11MissionDefinitionAsset", Root, 100);
            AssertAssetCount<Alpha09CraftingRecipeAsset>("t:Alpha09CraftingRecipeAsset", Root, 6);
            if (GameObject.Find("Alpha09_Hud")?.GetComponent<Alpha09Hud>() == null)
            {
                throw new InvalidOperationException("Alpha 0.9 HUD is missing.");
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("Alpha09 Validate passed: NPC=" + npcCount + ", Enemy=" + enemyCount
                + ", MiniBoss=" + miniBossCount + ", Boss=" + bossCount
                + ", Zones=" + zoneCount + ", Checkpoints=" + checkpointCount);
        }

        public static void BuildAndroidDevelopment()
        {
            Build();
            Validate();
            Directory.CreateDirectory("Builds/Android");
            PlayerSettings.bundleVersion = "0.9.1 Alpha";
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectConstants.BootstrapScenePath, ScenePath },
                locationPathName = AndroidOutput,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging
                    | BuildOptions.CleanBuildCache
            };
            BuildPipeline.BuildPlayer(options);
        }

        private static GeneratedAssets BuildGeneratedAssets()
        {
            var generated = new GeneratedAssets();
            var items = new List<H11ItemDefinitionAsset>();
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_MinorPotion.asset"));
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_RustySword.asset"));
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_WoodenShield.asset"));
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_BlueCrystal.asset"));
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_WolfMeat.asset"));
            AddUnique(items, AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Item_NaraFragment.asset"));

            for (var index = 1; index <= 100; index++)
            {
                var category = GetAlphaItemCategory(index);
                var slot = category == ItemCategory.Weapon
                    ? EquipmentSlot.Weapon
                    : category == ItemCategory.Armor
                        ? GetAlphaEquipmentSlot(index)
                        : EquipmentSlot.Relic;
                var item = CreateItem(ItemsRoot + "/Item_" + index.ToString("000") + ".asset",
                    "alpha-item-" + index.ToString("000"), GetAlphaItemName(index, category),
                    category, (ItemRarity)(index % 5), category == ItemCategory.Material ? 20 : 3,
                    category == ItemCategory.Material || category == ItemCategory.Consumable ? -1 : (int)slot,
                    8 + index, 3 + index / 2,
                    GetAlphaItemDescription(index, category));
                AddUnique(items, item);
            }

            generated.Items = items.ToArray();
            var missions = new List<H11MissionDefinitionAsset>();
            AddUnique(missions, AssetDatabase.LoadAssetAtPath<H11MissionDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Mission_Frontier.asset"));
            AddUnique(missions, AssetDatabase.LoadAssetAtPath<H11MissionDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Mission_Forge.asset"));
            AddUnique(missions, AssetDatabase.LoadAssetAtPath<H11MissionDefinitionAsset>(
                "Assets/Game/Config/Sprint2/Assets/Mission_Mines.asset"));
            for (var index = 1; index <= 100; index++)
            {
                var category = index <= 40 ? "Main" : index <= 80 ? "Side" : "Repeatable";
                var story = GetAlphaMissionSpec(index);
                var mission = CreateMission(MissionsRoot + "/Mission_" + index.ToString("000") + ".asset",
                    "alpha-mission-" + index.ToString("000"), story.Title, story.Description,
                    story.Objectives, 20 + index, 10 + index, "alpha-item-" + index.ToString("000"),
                    category, category == "Repeatable", story.PrerequisiteMissionId);
                AddUnique(missions, mission);
            }

            generated.Missions = missions.ToArray();
            generated.Recipes = new Alpha09CraftingRecipeAsset[6];
            generated.Recipes[0] = CreateRecipe("potion", "Poción menor", "minor-potion", 1,
                new[] { new IngredientData("alpha-item-011", 2), new IngredientData("blue-crystal", 1) });
            generated.Recipes[1] = CreateRecipe("sword", "Hoja de Nácar", "rusty-sword", 1,
                new[] { new IngredientData("alpha-item-012", 2), new IngredientData("alpha-item-013", 1) });
            generated.Recipes[2] = CreateRecipe("shield", "Escudo reforzado", "wooden-shield", 1,
                new[] { new IngredientData("alpha-item-014", 2), new IngredientData("alpha-item-015", 1) });
            generated.Recipes[3] = CreateRecipe("food", "Ración de camino", "wolf-meat", 2,
                new[] { new IngredientData("alpha-item-016", 2) });
            generated.Recipes[4] = CreateRecipe("amulet", "Amuleto de Brasa", "nara-fragment", 1,
                new[] { new IngredientData("alpha-item-012", 2), new IngredientData("alpha-item-016", 2) });
            generated.Recipes[5] = CreateRecipe("crystal", "Cristal pulido", "blue-crystal", 2,
                new[] { new IngredientData("alpha-item-013", 3) });

            generated.Npcs = BuildNpcAssets();
            generated.Enemies = BuildEnemyAssets();
            return generated;
        }

        private static H11NpcDefinition[] BuildNpcAssets()
        {
            var result = new H11NpcDefinition[15];
            result[0] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Nara.asset", "npc-nara",
                "Nara Velaquieta", H11NpcRole.QuestGiver,
                "La frontera cambia cada noche. Ayuda a quienes mantienen encendida la plaza.",
                "N", new[] { "alpha-mission-001", "alpha-mission-011" });
            result[1] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Blacksmith.asset", "npc-blacksmith",
                "Bruno Martillorojo", H11NpcRole.Blacksmith, "Puedo convertir materiales en equipo.", "H",
                new[] { "mission-forge", "alpha-mission-003" });
            result[2] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Merchant.asset", "npc-merchant",
                "Lía Monedaclara", H11NpcRole.Merchant, "Tengo suministros para cada viaje.", "C",
                Array.Empty<string>());
            result[3] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Healer.asset", "npc-healer",
                "Iria Manocálida", H11NpcRole.Healer, "Descansa; la senda no perdona.", "+",
                Array.Empty<string>());
            result[4] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Guard.asset", "npc-guard",
                "Tarek del Bastión", H11NpcRole.Guard, "La entrada a las minas permanece vigilada.", "G",
                new[] { "alpha-mission-007", "alpha-mission-019" });
            result[5] = CreateNpc("Assets/Game/Config/Sprint2/Assets/NPC_Explorer.asset", "npc-explorer",
                "Sira Cartalumbre", H11NpcRole.Explorer, "He marcado nuevos caminos.", "E",
                new[] { "alpha-mission-002", "mission-mines", "alpha-mission-006" });
            var roles = new[]
            {
                H11NpcRole.Innkeeper, H11NpcRole.Alchemist, H11NpcRole.Captain,
                H11NpcRole.Elder, H11NpcRole.Farmer, H11NpcRole.Miner,
                H11NpcRole.Fisher, H11NpcRole.Trainer, H11NpcRole.Priest
            };
            var names = new[]
            {
                "Posadero Brasa", "Alquimista Lila", "Capitana Alba", "Anciano Orión",
                "Campesina Nube", "Minero Carbón", "Pescador Marea", "Entrenadora Vela", "Sacerdote Lucero"
            };
            for (var index = 0; index < roles.Length; index++)
            {
                result[index + 6] = CreateNpc(NpcRoot + "/NPC_" + (index + 1).ToString("00") + ".asset",
                    "npc-alpha-" + (index + 1).ToString("00"), names[index], roles[index],
                    "La red de caminos necesita manos dispuestas.", roles[index].ToString().Substring(0, 1),
                    new[] { "alpha-mission-" + (index + 3).ToString("000") });
            }

            return result;
        }

        private static H11EnemyDefinitionAsset[] BuildEnemyAssets()
        {
            var result = new H11EnemyDefinitionAsset[17];
            var kinds = new[]
            {
                CombatantKind.Spider, CombatantKind.Bat, CombatantKind.Spirit, CombatantKind.Skeleton,
                CombatantKind.Zombie, CombatantKind.Demon, CombatantKind.DarkKnight, CombatantKind.DarkMage,
                CombatantKind.MiniBoss, CombatantKind.MiniBoss, CombatantKind.MiniBoss,
                CombatantKind.Boss, CombatantKind.Boss, CombatantKind.Boss, CombatantKind.Boss,
                CombatantKind.Boss, CombatantKind.Boss
            };
            var names = new[]
            {
                "Araña de Brasa", "Murciélago de Cueva", "Espíritu del Camino", "Esqueleto Errante",
                "Zombi de Mina", "Demonio de Nácar", "Caballero Umbrío", "Mago Umbrío",
                "Guardiana del Pantano", "Vigía de las Minas", "Cazador de la Cripta",
                "Rey de la Fortaleza", "Matriarca de Seda", "Mago del Eclipse", "Señor de la Frontera",
                "Príncipe del Umbral", "Soberano de Nácar"
            };
            for (var index = 0; index < result.Length; index++)
            {
                var lootPath = LootRoot + "/Loot_" + (index + 1).ToString("00") + ".asset";
                var loot = CreateLoot(lootPath, new[]
                {
                    new LootData("alpha-item-" + (index + 1).ToString("000"), 1, 0.55f),
                    new LootData("gold", 8 + index * 3, 1f)
                });
                result[index] = CreateEnemy(EnemiesRoot + "/Enemy_" + (index + 1).ToString("00") + ".asset",
                    "alpha-enemy-" + (index + 1).ToString("00"), names[index], kinds[index],
                    55 + index * 15, 9 + index * 2, Mathf.Max(0.55f, 1.45f - index * 0.04f),
                    3.5f + index * 0.2f, 1.1f + (index % 4) * 0.15f,
                    1.1f + index * 0.04f, 15 + index * 7, loot, index >= 11);
            }

            return result;
        }

        private static void BuildAlphaNpcs(H11WorldRuntime world, GeneratedAssets generated)
        {
            var positions = new[]
            {
                new GridPosition(4, 10), new GridPosition(6, 12), new GridPosition(8, 9),
                new GridPosition(4, 13), new GridPosition(2, 10), new GridPosition(10, 10),
                new GridPosition(7, 14), new GridPosition(9, 14), new GridPosition(11, 13),
                new GridPosition(14, 12), new GridPosition(16, 12), new GridPosition(18, 12),
                new GridPosition(20, 12), new GridPosition(22, 12), new GridPosition(24, 12)
            };
            var names = new[]
            {
                "Nara_Velaquieta", "H11_Herrero", "H11_Comerciante", "H11_Sanadora", "H11_Guardia",
                "H11_Explorador", "Alpha09_Posadero", "Alpha09_Alquimista", "Alpha09_Capitana",
                "Alpha09_Anciano", "Alpha09_Campesina", "Alpha09_Minero", "Alpha09_Pescador",
                "Alpha09_Entrenadora", "Alpha09_Sacerdote"
            };
            for (var index = 0; index < generated.Npcs.Length; index++)
            {
                var npc = FindOrCreate(names[index]);
                npc.layer = ProjectLayers.Enemy;
                npc.transform.position = GreyboxWorldCoordinates.ToWorld(positions[index], -0.25f);
                var controller = index == 2
                    ? (H11NpcController)GetOrAdd<H11MerchantController>(npc)
                    : GetOrAdd<H11NpcController>(npc);
                controller.Configure(generated.Npcs[index], world, ProjectConstants.H11NpcInteractionRange);
                if (controller is H11MerchantController merchant)
                {
                    merchant.ConfigureStock(generated.Items);
                }

                var legacyVisual = npc.transform.Find("NPC_Visual");
                if (legacyVisual != null)
                {
                    var legacyRenderer = legacyVisual.GetComponent<MeshRenderer>();
                    if (legacyRenderer != null)
                    {
                        legacyRenderer.enabled = false;
                    }
                }

                BuildSpriteVisual(npc.transform, "Alpha09_NpcSprite", LoadSprite(NaraSpritePath),
                    new Color(0.72f + (index % 2) * 0.12f, 0.82f, 1f, 1f),
                    new Vector2(0.7f, 0.95f), ProjectLayers.Enemy);
                var label = FindOrCreateTextMesh(npc.transform, "Alpha09_Nameplate");
                label.text = generated.Npcs[index].iconGlyph + " " + generated.Npcs[index].displayName;
                label.color = Color.white;
                label.characterSize = 0.04f;
                label.transform.localPosition = new Vector3(0f, 0.72f, -0.25f);
            }
        }

        private static void BuildAlphaZones(H11WorldRuntime world, Alpha09WorldRuntime alphaRuntime)
        {
            var root = FindOrCreate("H11_WorldZones");
            var zones = new[]
            {
                new ZoneData("Bastion", "Bastión", new GridPosition(4, 14), new Vector2(5.6f, 2.8f), "Brasa"),
                new ZoneData("Forest", "Bosque Inicial", new GridPosition(13, 7), new Vector2(5.4f, 2.8f), "Verde"),
                new ZoneData("Road", "Camino de la Frontera", new GridPosition(18, 9), new Vector2(5.2f, 2.4f), "Viento"),
                new ZoneData("Mines", "Minas", new GridPosition(23, 13), new Vector2(5.6f, 2.8f), "Piedra"),
                new ZoneData("CaveEntrance", "Entrada de Cueva", new GridPosition(27, 10), new Vector2(5.2f, 2.8f), "Sombra"),
                new ZoneData("DeepForest", "Bosque Profundo", new GridPosition(14, 4), new Vector2(5.2f, 2.6f), "Verde"),
                new ZoneData("Swamp", "Pantano", new GridPosition(18, 4), new Vector2(5.2f, 2.6f), "Niebla"),
                new ZoneData("Cemetery", "Cementerio", new GridPosition(22, 4), new Vector2(5.2f, 2.6f), "Frío"),
                new ZoneData("Caves", "Cuevas", new GridPosition(26, 5), new Vector2(5.2f, 2.6f), "Sombra"),
                new ZoneData("Fortress", "Fortaleza", new GridPosition(29, 7), new Vector2(4.8f, 2.6f), "Brasa"),
                new ZoneData("MainCity", "Ciudad Principal", new GridPosition(7, 17), new Vector2(5.2f, 2.4f), "Brasa"),
                new ZoneData("Port", "Puerto", new GridPosition(12, 17), new Vector2(5.2f, 2.4f), "Mar"),
                new ZoneData("Arena", "Arena", new GridPosition(18, 17), new Vector2(5.2f, 2.4f), "Viento"),
                new ZoneData("FirstContinent", "Primer Continente", new GridPosition(25, 17), new Vector2(6.2f, 2.4f), "Sol")
            };
            for (var index = 0; index < zones.Length; index++)
            {
                var data = zones[index];
                var zone = FindOrCreateChild(root.transform, "Alpha09_Zone_" + data.Id);
                zone.transform.position = GreyboxWorldCoordinates.ToWorld(data.Position, 0.2f);
                var box = GetOrAdd<BoxCollider2D>(zone);
                box.isTrigger = true;
                box.size = data.Size;
                box.offset = Vector2.zero;
                var trigger = GetOrAdd<H11ZoneTrigger>(zone);
                trigger.Configure(data.Id, world, data.DisplayName);
                var area = GetOrAdd<Alpha09ZoneArea>(zone);
                area.Configure(data.Id, data.Climate, alphaRuntime);
                BuildColoredVisual(zone.transform, "Alpha09_ZoneVisual", ZoneColor(index), data.Size,
                    ProjectLayers.WorldGround);
                var label = FindOrCreateTextMesh(zone.transform, "Alpha09_ZoneLabel");
                label.text = data.DisplayName;
                label.color = Color.white;
                label.characterSize = 0.045f;
                label.transform.localPosition = new Vector3(0f, 0.25f, -0.35f);
            }
        }

        private static void BuildCheckpoints(Alpha09WorldRuntime runtime)
        {
            var root = FindOrCreate("Alpha09_Checkpoints");
            var points = new[]
            {
                new GridPosition(4, 14), new GridPosition(13, 7), new GridPosition(23, 13),
                new GridPosition(22, 4), new GridPosition(29, 7), new GridPosition(12, 17)
            };
            var ids = new[] { "Bastion:checkpoint", "Forest:checkpoint", "Mines:checkpoint",
                "Cemetery:checkpoint", "Fortress:checkpoint", "Port:checkpoint" };
            for (var index = 0; index < points.Length; index++)
            {
                var checkpoint = FindOrCreateChild(root.transform, "Alpha09_Checkpoint_" + (index + 1));
                checkpoint.transform.position = GreyboxWorldCoordinates.ToWorld(points[index], -0.1f);
                var collider = GetOrAdd<CircleCollider2D>(checkpoint);
                collider.isTrigger = true;
                collider.radius = 0.45f;
                GetOrAdd<Alpha09Checkpoint>(checkpoint).Configure(ids[index], runtime);
                BuildColoredVisual(checkpoint.transform, "CheckpointVisual",
                    new Color(1f, 0.65f, 0.12f, 0.9f), new Vector2(0.45f, 0.45f), ProjectLayers.WorldGround);
            }
        }

        private static void BuildAlphaEnemies(H11WorldRuntime world, GeneratedAssets generated)
        {
            var player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                throw new InvalidOperationException("Alpha 0.9 requires the H10 player.");
            }

            var positions = new[]
            {
                new GridPosition(30, 0), new GridPosition(30, 2), new GridPosition(30, 4),
                new GridPosition(29, 0), new GridPosition(29, 2), new GridPosition(29, 4),
                new GridPosition(28, 0), new GridPosition(28, 2), new GridPosition(28, 4),
                new GridPosition(27, 0), new GridPosition(27, 2), new GridPosition(27, 4),
                new GridPosition(26, 0), new GridPosition(26, 2), new GridPosition(26, 4),
                new GridPosition(25, 0), new GridPosition(25, 2)
            };
            for (var index = 0; index < generated.Enemies.Length; index++)
            {
                BuildEnemy("Alpha09_Enemy_" + (index + 1).ToString("00"), positions[index],
                    generated.Enemies[index], world, player.transform);
            }
        }

        private static H11EnemyController BuildEnemy(string name, GridPosition position,
            H11EnemyDefinitionAsset definition, H11WorldRuntime world, Transform player)
        {
            var existing = GameObject.Find(name);
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }

            var enemy = new GameObject(name);
            enemy.layer = ProjectLayers.Enemy;
            enemy.transform.position = GreyboxWorldCoordinates.ToWorld(position, -0.35f);
            var body = enemy.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = enemy.AddComponent<CircleCollider2D>();
            collider.radius = 0.3f;
            BuildSpriteVisual(enemy.transform, "Alpha09_EnemyVisual",
                definition.isBoss ? LoadSprite(BossSpritePath) : LoadSprite(CharacterSpritePath),
                definition.isBoss ? new Color(1f, 0.35f, 0.45f, 1f)
                    : new Color(0.7f, 0.85f, 0.55f, 1f),
                new Vector2(0.8f, 0.8f), ProjectLayers.Enemy);
            var health = GetOrAdd<H4CombatHealth>(enemy);
            health.ConfigureMaxHealth(definition.maxHealth);
            var attacker = GetOrAdd<H4BasicAttacker>(enemy);
            attacker.Configure(definition.damage, definition.attackCooldown, definition.enemyId + "-attack");
            GetOrAdd<H4CombatFeedback>(enemy);
            var controller = GetOrAdd<H11EnemyController>(enemy);
            controller.Configure(definition, player, health, attacker);
            var bridge = GetOrAdd<H11EnemyEventBridge>(enemy);
            bridge.Configure(controller, world, definition.lootTable);
            var label = FindOrCreateTextMesh(enemy.transform, "Alpha09_Nameplate");
            label.text = definition.displayName;
            label.color = Color.white;
            label.characterSize = 0.035f;
            label.transform.localPosition = new Vector3(0f, 0.52f, -0.22f);
            return controller;
        }

        private static void BuildRespawnPoolFromScene()
        {
            var poolObject = FindOrCreate("H11_EnemyRespawnPool");
            var pool = GetOrAdd<H11EnemyRespawnPool>(poolObject);
            var members = UnityEngine.Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None);
            pool.Configure(ProjectConstants.H11EnemyRespawnSeconds, members.Length, members);
        }

        private static void BuildAlphaHud(Alpha09WorldRuntime runtime,
            Alpha09CraftingRecipeAsset[] recipeAssets)
        {
            var canvas = GameObject.Find("H3_MobileControls")?.GetComponent<Canvas>();
            if (canvas == null)
            {
                throw new InvalidOperationException("Alpha 0.9 requires H3_MobileControls.");
            }

            var root = FindOrCreateUi("Alpha09_Hud", canvas.transform);
            var panel = CreatePanel(root.transform, "WorldPanel", new Vector2(-24f, -24f),
                new Vector2(300f, 86f), new Color(0.02f, 0.08f, 0.12f, 0.86f));
            RemoveChildIfFound(panel.transform, "CraftButton");
            RemoveChildIfFound(panel.transform, "CraftStatus");
            var worldText = CreateText(panel.transform, "WorldStatus", "ZONA", 15,
                new Vector2(12f, -10f), new Vector2(276f, 58f), TextAnchor.UpperLeft,
                Color.white);
            var hud = GetOrAdd<Alpha09Hud>(root);
            hud.Configure(runtime, worldText, null, null, string.Empty);
            UnityEngine.Object.FindFirstObjectByType<H11RpgHud>()?.ConfigureCrafting(runtime);
        }

        private static void RemoveChildIfFound(Transform parent, string childName)
        {
            var child = parent.Find(childName);
            if (child != null)
            {
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
        }

        private static H11ItemDefinitionAsset CreateItem(string path, string id, string displayName,
            ItemCategory category, ItemRarity rarity, int maxStack, int equipmentSlot,
            int buyPrice, int sellPrice, string description)
        {
            var asset = LoadOrCreate<H11ItemDefinitionAsset>(path);
            asset.itemId = id;
            asset.displayName = displayName;
            asset.category = category;
            asset.rarity = rarity;
            asset.maxStack = maxStack;
            asset.equipmentSlot = equipmentSlot;
            asset.buyPrice = buyPrice;
            asset.sellPrice = sellPrice;
            asset.description = description;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11MissionDefinitionAsset CreateMission(string path, string id, string title,
            string description, MissionObjectiveData[] objectives,
            int experience, int gold, string rewardItemId, string category, bool repeatable,
            string prerequisite)
        {
            var asset = LoadOrCreate<H11MissionDefinitionAsset>(path);
            asset.missionId = id;
            asset.title = title;
            asset.description = description;
            asset.objectives = new H11MissionObjectiveAsset[objectives?.Length ?? 0];
            for (var index = 0; index < asset.objectives.Length; index++)
            {
                asset.objectives[index] = new H11MissionObjectiveAsset
                {
                    type = objectives[index].Type,
                    targetId = objectives[index].TargetId,
                    requiredAmount = objectives[index].RequiredAmount
                };
            }
            asset.experienceReward = experience;
            asset.goldReward = gold;
            asset.rewardItemId = rewardItemId;
            asset.category = category;
            asset.repeatable = repeatable;
            asset.prerequisiteMissionId = prerequisite;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11NpcDefinition CreateNpc(string path, string id, string displayName,
            H11NpcRole role, string dialogue, string glyph, string[] missions)
        {
            var asset = LoadOrCreate<H11NpcDefinition>(path);
            asset.npcId = id;
            asset.displayName = displayName;
            asset.role = role;
            asset.dialogue = dialogue;
            asset.greetingDialogue = GetNpcGreeting(displayName, dialogue);
            asset.activeMissionDialogue = GetNpcActiveDialogue(displayName);
            asset.completedMissionDialogue = GetNpcCompletedDialogue(displayName);
            asset.iconGlyph = glyph;
            asset.icon = LoadSprite(NaraSpritePath);
            asset.missionIds = missions;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11EnemyDefinitionAsset CreateEnemy(string path, string id, string name,
            CombatantKind kind, int health, int damage, float speed, float detection,
            float range, float cooldown, int experience, H11LootTableAsset loot, bool boss)
        {
            var asset = LoadOrCreate<H11EnemyDefinitionAsset>(path);
            asset.enemyId = id;
            asset.displayName = name;
            asset.combatantKind = kind;
            asset.maxHealth = health;
            asset.damage = damage;
            asset.movementSpeed = speed;
            asset.detectionRange = detection;
            asset.attackRange = range;
            asset.attackCooldown = cooldown;
            asset.experience = experience;
            asset.patrolRadius = 2.5f + (int)kind * 0.15f;
            asset.patrolInterval = boss ? 3.5f : 2.1f + (int)kind * 0.08f;
            asset.behaviorProfile = boss ? "Boss" : GetEnemyBehavior(kind);
            asset.abilityName = GetEnemyAbility(kind, boss);
            asset.zoneId = GetEnemyZone(kind, boss);
            asset.defense = Mathf.Clamp01(0.05f + (int)kind * 0.015f);
            asset.isBoss = boss;
            asset.lootTable = loot;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11LootTableAsset CreateLoot(string path, LootData[] entries)
        {
            if (path == "LootRoot/placeholder")
            {
                return null;
            }

            var asset = LoadOrCreate<H11LootTableAsset>(path);
            var result = new H11LootEntryAsset[entries.Length];
            for (var index = 0; index < entries.Length; index++)
            {
                result[index] = new H11LootEntryAsset
                {
                    itemId = entries[index].ItemId,
                    quantity = entries[index].Quantity,
                    probability = entries[index].Probability
                };
            }

            asset.entries = result;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Alpha09CraftingRecipeAsset CreateRecipe(string id, string displayName,
            string outputItemId, int outputQuantity, IngredientData[] ingredients)
        {
            var asset = LoadOrCreate<Alpha09CraftingRecipeAsset>(RecipesRoot + "/Recipe_" + id + ".asset");
            asset.recipeId = "alpha-recipe-" + id;
            asset.displayName = displayName;
            asset.outputItemId = outputItemId;
            asset.outputQuantity = outputQuantity;
            asset.ingredients = new Alpha09CraftingIngredientAsset[ingredients.Length];
            for (var index = 0; index < ingredients.Length; index++)
            {
                asset.ingredients[index] = new Alpha09CraftingIngredientAsset
                {
                    itemId = ingredients[index].ItemId,
                    quantity = ingredients[index].Quantity
                };
            }

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            if (File.Exists(path))
            {
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            }

            asset = ScriptableObject.CreateInstance<T>();
            asset.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureDirectories()
        {
            Directory.CreateDirectory(Root);
            Directory.CreateDirectory(ItemsRoot);
            Directory.CreateDirectory(MissionsRoot);
            Directory.CreateDirectory(NpcRoot);
            Directory.CreateDirectory(EnemiesRoot);
            Directory.CreateDirectory(LootRoot);
            Directory.CreateDirectory(RecipesRoot);
        }

        private static void AssertAssetCount<T>(string filter, string folder, int minimum)
            where T : UnityEngine.Object
        {
            var count = 0;
            foreach (var guid in AssetDatabase.FindAssets(filter, new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains(" 2"))
                {
                    continue;
                }

                if (AssetDatabase.LoadAssetAtPath<T>(path) != null)
                {
                    count++;
                }
            }

            if (count < minimum)
            {
                throw new InvalidOperationException("Expected " + minimum + " " + typeof(T).Name
                    + " assets under " + folder + ", found " + count + ".");
            }
        }

        private static ItemCategory GetAlphaItemCategory(int index)
        {
            if (index <= 4)
            {
                return ItemCategory.Weapon;
            }

            if (index <= 10)
            {
                return ItemCategory.Armor;
            }

            if (index <= 16 || index >= 21 && index % 4 == 1)
            {
                return ItemCategory.Material;
            }

            if (index == 19 || index >= 21 && index % 7 == 0)
            {
                return ItemCategory.Food;
            }

            return ItemCategory.Consumable;
        }

        private static EquipmentSlot GetAlphaEquipmentSlot(int index)
        {
            switch (index)
            {
                case 5: return EquipmentSlot.Armor;
                case 6: return EquipmentSlot.Helmet;
                case 7: return EquipmentSlot.Boots;
                case 8: return EquipmentSlot.Gloves;
                case 9: return EquipmentSlot.Ring;
                case 10: return EquipmentSlot.Amulet;
                default: return EquipmentSlot.Armor;
            }
        }

        private static string GetAlphaItemName(int index, ItemCategory category)
        {
            var names = new[]
            {
                "Espada de Brasa", "Hoja del Vigía", "Martillo del Minero", "Daga de Ceniza",
                "Coraza del Bastión", "Capucha del Explorador", "Botas del Pantano", "Guantes de Brasa",
                "Anillo del Viento", "Amuleto de la Cueva", "Cristal de Nácar", "Mineral de Brasa",
                "Piel de Mordeluz", "Colmillo de Lobo", "Seda de Araña", "Hierba del Pantano",
                "Poción menor", "Poción mayor", "Ración del viajero", "Antídoto"
            };
            if (index <= names.Length)
            {
                return names[index - 1];
            }

            var categoryName = category == ItemCategory.Weapon ? "Arma"
                : category == ItemCategory.Armor ? "Pieza de armadura"
                : category == ItemCategory.Material ? "Material"
                : category == ItemCategory.Food ? "Ración" : "Suministro";
            return categoryName + " de expansión " + index.ToString("000");
        }

        private static string GetAlphaItemDescription(int index, ItemCategory category)
        {
            if (index == 11) return "Cristal nacarado que conserva la luz del bastión.";
            if (index == 12) return "Mineral caliente extraído de las minas silenciosas.";
            if (index == 13) return "Piel resistente dejada por un Mordeluz.";
            if (index == 14) return "Colmillo afilado de un lobo del bosque inicial.";
            if (index == 15) return "Seda brillante de una araña de brasa.";
            if (index == 16) return "Hierba húmeda usada por los alquimistas del pantano.";
            if (index == 17) return "Recupera una pequeña cantidad de vida.";
            if (index == 18) return "Una poción concentrada para viajes peligrosos.";
            if (index == 19) return "Comida sencilla preparada para una jornada de exploración.";
            if (index == 20) return "Neutraliza los efectos de criaturas del pantano.";
            return category == ItemCategory.Weapon ? "Equipo forjado para los caminos de Lumbre de Nácar."
                : category == ItemCategory.Armor ? "Protección adaptada a una zona del primer continente."
                : category == ItemCategory.Material ? "Recurso útil para fabricar y comerciar."
                : "Suministro preparado para una expedición.";
        }

        private static AlphaMissionSpec GetAlphaMissionSpec(int index)
        {
            var mainTitles = new[]
            {
                "Acto I — La luz del Bastión", "Acto II — Sombras del bosque",
                "Acto III — Las minas silenciosas", "Acto III — Bajo la piedra",
                "Acto IV — El Resonante", "Acto IV — Voces del cementerio",
                "Acto V — El camino a la fortaleza", "Acto V — La muralla umbría",
                "El puerto de las mareas", "La prueba de la arena",
                "La ciudad que recuerda", "Cartas desde el pantano",
                "La seda en la oscuridad", "El mago del eclipse",
                "La guardia del capitán", "El precio del silencio",
                "El corazón de las minas", "El último viajero",
                "La puerta de la fortaleza", "Lumbre de Nácar"
            };
            if (index <= mainTitles.Length)
            {
                return new AlphaMissionSpec(mainTitles[index - 1],
                    GetMainMissionDescription(index), GetMainMissionObjectives(index),
                    index == 1 ? string.Empty : "alpha-mission-" + (index - 1).ToString("000"));
            }

            if (index <= 40)
            {
                var sideTitles = new[]
                {
                    "Suministros para el bastión", "La ruta de los exploradores", "Mineral para Bruno",
                    "Hierbas de Iria", "Los carteles de Tarek", "Una luz en el bosque",
                    "El mapa de Sira", "Pieles para el invierno", "La campana del puerto", "Pan de camino",
                    "La deuda del minero", "Seda para la costurera", "Cristales del barranco", "El sendero seguro",
                    "Una señal en la niebla", "El vigía de la arena", "El recado del capitán", "Agua para las minas",
                    "La llave de la cripta", "El fuego de regreso"
                };
                return new AlphaMissionSpec(sideTitles[index - 21],
                    "Una tarea secundaria que ayuda a una persona concreta del primer continente.",
                    new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone,
                        new[] { "Forest", "DeepForest", "Mines", "Swamp", "Cemetery", "Port", "Arena" }[(index - 21) % 7], 1) },
                    string.Empty);
            }

            if (index <= 50)
            {
                var repeatableTargets = new[] { CombatantKind.Lobo, CombatantKind.Spider,
                    CombatantKind.Bat, CombatantKind.Zombie, CombatantKind.Skeleton };
                var target = repeatableTargets[(index - 41) % repeatableTargets.Length];
                return new AlphaMissionSpec("Patrulla repetible — " + target,
                    "Un encargo repetible para mantener despejado el camino.",
                    new[] { new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, target.ToString(), 2) },
                    string.Empty);
            }

            return new AlphaMissionSpec("Encargo de expansión " + index.ToString("000"),
                "Contenido reservado para ampliar la campaña de Lumbre de Nácar.",
                new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "FirstContinent", 1) },
                string.Empty);
        }

        private static string GetMainMissionDescription(int index)
        {
            switch (index)
            {
                case 1: return "Nara te pide reconocer el bosque y demostrar que puedes proteger el Bastión.";
                case 2: return "Sira ha encontrado señales extrañas entre los árboles del bosque profundo.";
                case 3: return "Los mineros necesitan ayuda para descubrir de dónde viene la corrupción.";
                case 4: return "La entrada de la cueva oculta una veta que no debería estar allí.";
                case 5: return "El Resonante guarda el origen de la amenaza bajo la montaña.";
                case 6: return "Las voces del cementerio conducen hacia la siguiente parte del mapa.";
                case 7: return "El camino a la fortaleza está abierto, pero no es seguro.";
                default: return "La campaña avanza hacia el corazón de la corrupción de Nácar.";
            }
        }

        private static MissionObjectiveData[] GetMainMissionObjectives(int index)
        {
            switch (index)
            {
                case 1: return new[] { new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-nara", 1),
                    new MissionObjectiveData(MissionObjectiveType.VisitZone, "Forest", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.Lobo.ToString(), 1) };
                case 2: return new[] { new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-explorer", 1),
                    new MissionObjectiveData(MissionObjectiveType.VisitZone, "DeepForest", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.Spider.ToString(), 2) };
                case 3: return new[] { new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-alpha-06", 1),
                    new MissionObjectiveData(MissionObjectiveType.VisitZone, "Mines", 1),
                    new MissionObjectiveData(MissionObjectiveType.CollectItem, "alpha-item-012", 2) };
                case 4: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "CaveEntrance", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.Golem.ToString(), 1),
                    new MissionObjectiveData(MissionObjectiveType.CollectItem, "alpha-item-013", 1) };
                case 5: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.MiniBoss.ToString(), 1) };
                case 6: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Cemetery", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.Skeleton.ToString(), 2) };
                case 7: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Fortress", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.DarkKnight.ToString(), 1) };
                case 8: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.Boss.ToString(), 1) };
                case 9: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Port", 1),
                    new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-alpha-03", 1) };
                case 10: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Arena", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.Boss.ToString(), 1) };
                case 11: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "MainCity", 1),
                    new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-nara", 1) };
                case 12: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Swamp", 1),
                    new MissionObjectiveData(MissionObjectiveType.CollectItem, "alpha-item-016", 2) };
                case 13: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.DarkMage.ToString(), 1),
                    new MissionObjectiveData(MissionObjectiveType.CollectItem, "alpha-item-011", 1) };
                case 14: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.DarkMage.ToString(), 1) };
                case 15: return new[] { new MissionObjectiveData(MissionObjectiveType.DeliverItem, "alpha-item-012", 1),
                    new MissionObjectiveData(MissionObjectiveType.TalkToNpc, "npc-alpha-03", 1) };
                case 16: return new[] { new MissionObjectiveData(MissionObjectiveType.EscortNpc, "npc-alpha-06", 1) };
                case 17: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Caves", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.Zombie.ToString(), 2) };
                case 18: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.Boss.ToString(), 1) };
                case 19: return new[] { new MissionObjectiveData(MissionObjectiveType.VisitZone, "Fortress", 1),
                    new MissionObjectiveData(MissionObjectiveType.DefeatEnemy, CombatantKind.DarkKnight.ToString(), 2) };
                default: return new[] { new MissionObjectiveData(MissionObjectiveType.DefeatBoss, CombatantKind.Boss.ToString(), 1),
                    new MissionObjectiveData(MissionObjectiveType.VisitZone, "FirstContinent", 1) };
            }
        }

        private static string GetNpcGreeting(string displayName, string fallback)
        {
            if (displayName == "Nara Velaquieta") return "Nara: La luz del Bastión no se apagará mientras sigamos unidos.";
            if (displayName == "Bruno Martillorojo") return "Bruno: El metal recuerda cada golpe bien dado.";
            if (displayName == "Lía Monedaclara") return "Lía: Mira bien tus monedas; cada viaje tiene un precio.";
            if (displayName == "Iria Manocálida") return "Iria: Respira. El cuerpo también necesita un descanso.";
            if (displayName == "Tarek del Bastión") return "Tarek: Nadie cruza la puerta sin conocer el riesgo.";
            if (displayName == "Sira Cartalumbre") return "Sira: Mis mapas cambian cuando cae la noche.";
            return fallback;
        }

        private static string GetNpcActiveDialogue(string displayName)
        {
            if (displayName == "Nara Velaquieta") return "Nara: Sigue las señales y vuelve antes de que oscurezca.";
            if (displayName == "Bruno Martillorojo") return "Bruno: Aún necesito esos materiales para terminar el encargo.";
            if (displayName == "Lía Monedaclara") return "Lía: Cuando termines, te prepararé suministros para la siguiente ruta.";
            if (displayName == "Iria Manocálida") return "Iria: La misión sigue abierta; no arriesgues la vida por orgullo.";
            if (displayName == "Tarek del Bastión") return "Tarek: Mantén los ojos abiertos. La frontera tiene memoria.";
            if (displayName == "Sira Cartalumbre") return "Sira: Marca cada sendero que cruces y comparte lo que encuentres.";
            return "El encargo sigue activo. Regresa cuando hayas cumplido tu parte.";
        }

        private static string GetNpcCompletedDialogue(string displayName)
        {
            if (displayName == "Nara Velaquieta") return "Nara: Has ganado tu lugar entre quienes protegen la lumbre.";
            if (displayName == "Bruno Martillorojo") return "Bruno: El trabajo está hecho. Que este equipo resista tu próxima batalla.";
            if (displayName == "Lía Monedaclara") return "Lía: Un trato cumplido vale más que una bolsa llena.";
            if (displayName == "Iria Manocálida") return "Iria: Tu esfuerzo ha devuelto un poco de calma al camino.";
            return "Buen trabajo. La frontera está un poco más segura gracias a ti.";
        }

        private static string GetEnemyBehavior(CombatantKind kind)
        {
            if (kind == CombatantKind.Golem) return "Sentinel";
            if (kind == CombatantKind.Bat || kind == CombatantKind.Spider) return "Charger";
            if (kind == CombatantKind.DarkMage || kind == CombatantKind.Spirit) return "Caster";
            return "Patrol";
        }

        private static string GetEnemyAbility(CombatantKind kind, bool boss)
        {
            if (boss) return "Fase de furia";
            if (kind == CombatantKind.Golem) return "Golpe pesado";
            if (kind == CombatantKind.DarkMage || kind == CombatantKind.Spirit) return "Onda umbría";
            if (kind == CombatantKind.Spider) return "Emboscada de seda";
            return "Ataque básico";
        }

        private static string GetEnemyZone(CombatantKind kind, bool boss)
        {
            if (boss) return "Fortress";
            switch (kind)
            {
                case CombatantKind.Spider: return "DeepForest";
                case CombatantKind.Bat: return "CaveEntrance";
                case CombatantKind.Golem: return "Mines";
                case CombatantKind.Skeleton: return "Cemetery";
                case CombatantKind.Zombie: return "Swamp";
                case CombatantKind.DarkKnight: return "Fortress";
                case CombatantKind.DarkMage: return "Caves";
                default: return "Forest";
            }
        }

        private static void AddUnique<T>(List<T> list, T asset) where T : UnityEngine.Object
        {
            if (asset == null || list.Contains(asset))
            {
                return;
            }

            list.Add(asset);
        }

        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject FindOrCreate(string name)
        {
            return GameObject.Find(name) ?? new GameObject(name);
        }

        private static GameObject FindOrCreateChild(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                return child.gameObject;
            }

            var result = new GameObject(name);
            result.transform.SetParent(parent, false);
            return result;
        }

        private static T GetOrAdd<T>(GameObject gameObject) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            if (component != null)
            {
                return component;
            }

            return gameObject.AddComponent(typeof(T)) as T;
        }

        private static void BuildSpriteVisual(Transform parent, string name, Sprite sprite,
            Color color, Vector2 size, int layer)
        {
            var existing = parent.Find(name);
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing.gameObject);
            }

            var child = new GameObject(name, typeof(SpriteRenderer));
            child.transform.SetParent(parent, false);
            var renderer = child.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = 3;
            child.layer = layer;
            child.transform.localPosition = new Vector3(0f, 0f, -0.1f);
            child.transform.localScale = new Vector3(size.x, size.y, 1f);
        }

        private static void BuildColoredVisual(Transform parent, string name, Color color,
            Vector2 size, int layer)
        {
            var child = FindOrCreateChild(parent, name);
            if (child.GetComponent<MeshFilter>() == null)
            {
                UnityEngine.Object.DestroyImmediate(child);
                child = GameObject.CreatePrimitive(PrimitiveType.Quad);
                child.name = name;
                child.transform.SetParent(parent, false);
            }

            child.layer = layer;
            child.transform.localPosition = new Vector3(0f, 0f, -0.1f);
            child.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = child.GetComponent<MeshRenderer>();
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (renderer.sharedMaterial == null || renderer.sharedMaterial.shader == null
                || renderer.sharedMaterial.shader.name != "Sprites/Default")
            {
                renderer.sharedMaterial = new Material(shader);
            }

            renderer.sharedMaterial.color = color;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static TextMesh FindOrCreateTextMesh(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child == null)
            {
                child = new GameObject(name, typeof(TextMesh)).transform;
                child.SetParent(parent, false);
            }

            var mesh = GetOrAdd<TextMesh>(child.gameObject);
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return mesh;
        }

        private static GameObject FindOrCreateUi(string name, Transform parent)
        {
            var child = FindDescendant(parent, name);
            if (child != null)
            {
                return child.gameObject;
            }

            var result = new GameObject(name, typeof(RectTransform));
            result.transform.SetParent(parent, false);
            result.layer = ProjectLayers.PlayerUi;
            return result;
        }

        private static Transform FindDescendant(Transform parent, string name)
        {
            if (parent == null)
            {
                return null;
            }

            if (parent.name == name)
            {
                return parent;
            }

            for (var index = 0; index < parent.childCount; index++)
            {
                var result = FindDescendant(parent.GetChild(index), name);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 position,
            Vector2 size, Color color)
        {
            var panel = FindOrCreateUi(name, parent);
            var rect = GetOrAdd<RectTransform>(panel);
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = GetOrAdd<Image>(panel);
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize,
            Vector2 position, Vector2 size, TextAnchor anchor, Color color)
        {
            var textObject = FindOrCreateUi(name, parent);
            var rect = GetOrAdd<RectTransform>(textObject);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = GetOrAdd<Text>(textObject);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = color;
            text.text = content;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label,
            Vector2 position, Vector2 size, Color color)
        {
            var buttonObject = FindOrCreateUi(name, parent);
            var rect = GetOrAdd<RectTransform>(buttonObject);
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = GetOrAdd<Image>(buttonObject);
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = color;
            var button = GetOrAdd<Button>(buttonObject);
            button.targetGraphic = image;
            var labelText = CreateText(buttonObject.transform, "Label", label, 13, Vector2.zero,
                size, TextAnchor.MiddleCenter, Color.white);
            labelText.raycastTarget = false;
            return button;
        }

        private static Color ZoneColor(int index)
        {
            return Color.HSVToRGB(Mathf.Repeat(0.12f + index * 0.071f, 1f), 0.52f, 0.72f);
        }

        private readonly struct IngredientData
        {
            public IngredientData(string itemId, int quantity)
            {
                ItemId = itemId;
                Quantity = quantity;
            }

            public string ItemId { get; }
            public int Quantity { get; }
        }

        private readonly struct LootData
        {
            public LootData(string itemId, int quantity, float probability)
            {
                ItemId = itemId;
                Quantity = quantity;
                Probability = probability;
            }

            public string ItemId { get; }
            public int Quantity { get; }
            public float Probability { get; }
        }

        private readonly struct ZoneData
        {
            public ZoneData(string id, string displayName, GridPosition position, Vector2 size, string climate)
            {
                Id = id;
                DisplayName = displayName;
                Position = position;
                Size = size;
                Climate = climate;
            }

            public string Id { get; }
            public string DisplayName { get; }
            public GridPosition Position { get; }
            public Vector2 Size { get; }
            public string Climate { get; }
        }

        private readonly struct MissionObjectiveData
        {
            public MissionObjectiveData(MissionObjectiveType type, string targetId, int requiredAmount)
            {
                Type = type;
                TargetId = targetId;
                RequiredAmount = requiredAmount;
            }

            public MissionObjectiveType Type { get; }
            public string TargetId { get; }
            public int RequiredAmount { get; }
        }

        private readonly struct AlphaMissionSpec
        {
            public AlphaMissionSpec(string title, string description,
                MissionObjectiveData[] objectives, string prerequisiteMissionId)
            {
                Title = title;
                Description = description;
                Objectives = objectives;
                PrerequisiteMissionId = prerequisiteMissionId;
            }

            public string Title { get; }
            public string Description { get; }
            public MissionObjectiveData[] Objectives { get; }
            public string PrerequisiteMissionId { get; }
        }

        private sealed class GeneratedAssets
        {
            public H11ItemDefinitionAsset[] Items;
            public H11MissionDefinitionAsset[] Missions;
            public H11NpcDefinition[] Npcs;
            public H11EnemyDefinitionAsset[] Enemies;
            public Alpha09CraftingRecipeAsset[] Recipes;
        }
    }
}
