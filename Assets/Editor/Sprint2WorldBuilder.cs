using System;
using System.Collections.Generic;
using System.IO;
using Lumbre.Game.Client;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.Missions;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.UI;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Constants;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lumbre.Game.Editor
{
    public static class Sprint2WorldBuilder
    {
        private const string ScenePath = ProjectConstants.VerticalSliceScenePath;
        private const string ConfigRoot = "Assets/Game/Config/Sprint2";
        private const string AssetRoot = ConfigRoot + "/Assets";
        private const string MaterialRoot = ConfigRoot + "/Materials";

        public const string AndroidOutput = "Builds/Android/LumbreDeNacar-v0.8.1-Sprint2.apk";

        public static void Build()
        {
            H103BodyCombatBuilder.Build();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EnsureDirectories();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            if (!PrepareGeneratedAssets())
            {
                // A previous interrupted editor refresh can leave a native
                // asset with a missing m_Script reference. The cleanup is
                // deliberately isolated; the next Build invocation recreates
                // the assets after Unity has completed the import.
                Debug.Log("Sprint 2 asset repair completed; run Build again to recreate assets.");
                return;
            }

            var assets = BuildAssets();
            var worldObject = FindOrCreate("H11_WorldRuntime");
            var world = GetOrAdd<H11WorldRuntime>(worldObject);
            world.Configure(
                GameObject.Find("H5_MissionRuntime")?.GetComponent<H5MissionRuntime>(),
                assets.Missions,
                assets.Items);

            BuildNpc("Nara_Velaquieta", new GridPosition(4, 10), assets.Nara, world, false, null);
            BuildNpc("H11_Herrero", new GridPosition(6, 12), assets.Blacksmith, world, false, null);
            BuildNpc("H11_Comerciante", new GridPosition(8, 9), assets.Merchant, world, true, assets.Items);
            BuildNpc("H11_Sanadora", new GridPosition(4, 13), assets.Healer, world, false, null);
            BuildNpc("H11_Guardia", new GridPosition(2, 10), assets.Guard, world, false, null);
            BuildNpc("H11_Explorador", new GridPosition(10, 10), assets.Explorer, world, false, null);

            BuildZones(world);
            var player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                throw new InvalidOperationException("Sprint 2 requires the H10 player.");
            }

            var interaction = GetOrAdd<H11PlayerInteractionController>(player);
            var legacyMission = player.GetComponent<H5PlayerMissionController>();
            if (legacyMission != null)
            {
                // Keep the legacy API for H5 regression tests; the runtime input
                // path is owned by the scalable interaction system from Sprint 2.
                legacyMission.enabled = false;
            }

            var lobo = BuildEnemy("H11_Lobo", new GridPosition(14, 5), assets.Lobo, world, player.transform);
            // Keep the new Sprint 2 encounters out of the legacy H4B arena so
            // regression tests and the Resonante prototype retain deterministic
            // target selection when the player is moved there.
            var golem = BuildEnemy("H11_Golem", new GridPosition(20, 5), assets.Golem, world, player.transform);
            var miniBoss = BuildEnemy("H11_MiniBoss", new GridPosition(30, 5), assets.MiniBoss, world, player.transform);
            BuildRespawnPool(new[] { lobo, golem, miniBoss });
            BuildHud(world, interaction);

            var marker = GameObject.Find("H2_Greybox")?.GetComponent<GameSceneMarker>();
            if (marker != null)
            {
                marker.Marker = "Sprint2_H11_H12_H13";
            }

            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        public static void Validate()
        {
            H103BodyCombatBuilder.Validate();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var world = GameObject.Find("H11_WorldRuntime")?.GetComponent<H11WorldRuntime>();
            if (world == null)
            {
                throw new InvalidOperationException("H11 world runtime is missing.");
            }

            var npcCount = UnityEngine.Object.FindObjectsByType<H11NpcController>(FindObjectsSortMode.None).Length;
            if (npcCount < 6)
            {
                throw new InvalidOperationException($"Expected at least 6 Sprint 2 NPCs, found {npcCount}.");
            }

            var enemyCount = UnityEngine.Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None).Length;
            if (enemyCount < 3)
            {
                throw new InvalidOperationException($"Expected 3 Sprint 2 enemy variants, found {enemyCount}.");
            }

            var respawnPool = GameObject.Find("H11_EnemyRespawnPool")?.GetComponent<H11EnemyRespawnPool>();
            if (respawnPool == null || respawnPool.Members == null || respawnPool.Members.Count < 3)
            {
                throw new InvalidOperationException("Sprint 2 enemy respawn pool is missing or incomplete.");
            }

            var zoneCount = UnityEngine.Object.FindObjectsByType<H11ZoneTrigger>(FindObjectsSortMode.None).Length;
            if (zoneCount < 5)
            {
                throw new InvalidOperationException($"Expected 5 world zones, found {zoneCount}.");
            }

            ValidateAsset<H11NpcDefinition>("NPC_Nara.asset");
            ValidateAsset<H11MissionDefinitionAsset>("Mission_Frontier.asset");
            ValidateAsset<H11ItemDefinitionAsset>("Item_MinorPotion.asset");
            ValidateAsset<H11EnemyDefinitionAsset>("Enemy_Lobo.asset");
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        public static void ProbeAssets()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            var main = AssetDatabase.LoadMainAssetAtPath(AssetRoot + "/Item_MinorPotion.asset");
            Debug.Log("Sprint2 item asset loaded: "
                + (AssetDatabase.LoadAssetAtPath<H11ItemDefinitionAsset>(AssetRoot + "/Item_MinorPotion.asset") != null));
            Debug.Log("Sprint2 item main type: " + (main == null ? "null" : main.GetType().FullName));
            Debug.Log("Sprint2 NPC asset loaded: "
                + (AssetDatabase.LoadAssetAtPath<H11NpcDefinition>(AssetRoot + "/NPC_Nara.asset") != null));
        }

        public static void BuildAndroidDevelopment()
        {
            Build();
            Validate();
            var scenes = new[] { ProjectConstants.BootstrapScenePath, ScenePath };
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = AndroidOutput,
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging | BuildOptions.CleanBuildCache,
                targetGroup = BuildTargetGroup.Android
            };
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            BuildPipeline.BuildPlayer(options);
        }

        private static void EnsureDirectories()
        {
            Directory.CreateDirectory(AssetRoot);
            Directory.CreateDirectory(MaterialRoot);
        }

        private static bool PrepareGeneratedAssets()
        {
            var invalid = false;
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_MinorPotion.asset");
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_RustySword.asset");
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_WoodenShield.asset");
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_BlueCrystal.asset");
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_WolfMeat.asset");
            invalid |= DeleteIfInvalid<H11ItemDefinitionAsset>("Item_NaraFragment.asset");
            invalid |= DeleteIfInvalid<H11LootTableAsset>("Loot_Lobo.asset");
            invalid |= DeleteIfInvalid<H11LootTableAsset>("Loot_Golem.asset");
            invalid |= DeleteIfInvalid<H11LootTableAsset>("Loot_MiniBoss.asset");
            invalid |= DeleteIfInvalid<H11EnemyDefinitionAsset>("Enemy_Lobo.asset");
            invalid |= DeleteIfInvalid<H11EnemyDefinitionAsset>("Enemy_Golem.asset");
            invalid |= DeleteIfInvalid<H11EnemyDefinitionAsset>("Enemy_MiniBoss.asset");
            invalid |= DeleteIfInvalid<H11MissionDefinitionAsset>("Mission_Frontier.asset");
            invalid |= DeleteIfInvalid<H11MissionDefinitionAsset>("Mission_Forge.asset");
            invalid |= DeleteIfInvalid<H11MissionDefinitionAsset>("Mission_Mines.asset");
            if (invalid)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            }

            return !invalid;
        }

        private static bool DeleteIfInvalid<T>(string fileName) where T : UnityEngine.Object
        {
            var path = AssetRoot + "/" + fileName;
            if (!File.Exists(path) || AssetDatabase.LoadAssetAtPath<T>(path) != null)
            {
                return false;
            }

            AssetDatabase.DeleteAsset(path);
            return true;
        }

        private static AssetSet BuildAssets()
        {
            var potion = CreateItem("Item_MinorPotion.asset", "minor-potion", "Poción menor",
                ItemCategory.Consumable, ItemRarity.Common, 10, -1, 6, 3,
                "Recupera una pequeña cantidad de vida.");
            var sword = CreateItem("Item_RustySword.asset", "rusty-sword", "Espada oxidada",
                ItemCategory.Weapon, ItemRarity.Common, 1, (int)EquipmentSlot.Weapon, 20, 8,
                "Una espada sencilla, pero útil.");
            var shield = CreateItem("Item_WoodenShield.asset", "wooden-shield", "Escudo de madera",
                ItemCategory.Armor, ItemRarity.Common, 1, (int)EquipmentSlot.Shield, 18, 7,
                "Protección básica para aventureros.");
            var crystal = CreateItem("Item_BlueCrystal.asset", "blue-crystal", "Cristal azul",
                ItemCategory.Material, ItemRarity.Uncommon, 20, -1, 8, 4,
                "Un fragmento brillante de las minas.");
            var meat = CreateItem("Item_WolfMeat.asset", "wolf-meat", "Carne de lobo",
                ItemCategory.Food, ItemRarity.Common, 10, -1, 5, 2,
                "Alimento obtenido en el bosque.");
            var relic = CreateItem("Item_NaraFragment.asset", "nara-fragment", "Fragmento de Nara",
                ItemCategory.Misc, ItemRarity.Rare, 1, (int)EquipmentSlot.Relic, 40, 20,
                "Una reliquia vinculada a la historia de la plaza.");

            var loboLoot = CreateLoot("Loot_Lobo.asset", new[]
            {
                new LootAssetEntry("wolf-meat", 1, 1f),
                new LootAssetEntry("blue-crystal", 1, 0.45f),
                new LootAssetEntry("gold", 8, 1f)
            });
            var golemLoot = CreateLoot("Loot_Golem.asset", new[]
            {
                new LootAssetEntry("blue-crystal", 2, 1f),
                new LootAssetEntry("gold", 18, 1f)
            });
            var bossLoot = CreateLoot("Loot_MiniBoss.asset", new[]
            {
                new LootAssetEntry("rusty-sword", 1, 0.75f),
                new LootAssetEntry("wooden-shield", 1, 0.45f),
                new LootAssetEntry("gold", 35, 1f)
            });

            var lobo = CreateEnemy("Enemy_Lobo.asset", "enemy-lobo", "Lobo", Lumbre.Game.Domain.Events.CombatantKind.Lobo,
                45, 8, 1.7f, 5f, 1.1f, 1.2f, loboLoot);
            var golem = CreateEnemy("Enemy_Golem.asset", "enemy-golem", "Gólem", Lumbre.Game.Domain.Events.CombatantKind.Golem,
                150, 22, 0.65f, 3.75f, 1.2f, 1.5f, golemLoot);
            var boss = CreateEnemy("Enemy_MiniBoss.asset", "enemy-miniboss", "Guardián de las minas",
                Lumbre.Game.Domain.Events.CombatantKind.MiniBoss, 260, 30, 0.9f, 6.5f, 1.3f, 1.1f, bossLoot);

            var frontier = CreateMission("Mission_Frontier.asset", "mission-frontier", "Primeros pasos",
                "Habla con el explorador, visita el bosque y derrota a un lobo.",
                new[]
                {
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.TalkToNpc, "npc-explorer", 1),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.VisitZone, "Forest", 1),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.DefeatEnemy, "Lobo", 1)
                }, 35, 30, "nara-fragment");
            var forge = CreateMission("Mission_Forge.asset", "mission-forge", "Materiales para el bastión",
                "El herrero necesita cristales azules y carne para preparar suministros.",
                new[]
                {
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.TalkToNpc, "npc-blacksmith", 1),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.CollectItem, "blue-crystal", 2),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.CollectItem, "wolf-meat", 1)
                }, 45, 45, "rusty-sword");
            var mine = CreateMission("Mission_Mines.asset", "mission-mines", "Eco de las minas",
                "Explora la entrada de la cueva y derrota al guardián.",
                new[]
                {
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.TalkToNpc, "npc-explorer", 1),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.VisitZone, "CaveEntrance", 1),
                    new MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType.DefeatEnemy, "MiniBoss", 1)
                }, 80, 100, "wooden-shield");

            var nara = CreateNpc("NPC_Nara.asset", "npc-nara", "Nara Velaquieta", H11NpcRole.QuestGiver,
                "La frontera cambia cada noche. Ayuda a quienes mantienen encendida la plaza.",
                new[] { "mission-frontier" });
            var blacksmith = CreateNpc("NPC_Blacksmith.asset", "npc-blacksmith", "Bruno Martillorojo",
                H11NpcRole.Blacksmith, "Si traes materiales, puedo convertirlos en algo útil.", new[] { "mission-forge" });
            var merchant = CreateNpc("NPC_Merchant.asset", "npc-merchant", "Lía Monedaclara",
                H11NpcRole.Merchant, "Tengo suministros para cada viaje.", Array.Empty<string>());
            var healer = CreateNpc("NPC_Healer.asset", "npc-healer", "Iria Manocálida",
                H11NpcRole.Healer, "Descansa un momento; la senda no perdona.", Array.Empty<string>());
            var guard = CreateNpc("NPC_Guard.asset", "npc-guard", "Tarek del Bastión",
                H11NpcRole.Guard, "La entrada a las minas permanece vigilada.", Array.Empty<string>());
            var explorer = CreateNpc("NPC_Explorer.asset", "npc-explorer", "Sira Cartalumbre",
                H11NpcRole.Explorer, "He marcado nuevos caminos en el bosque.", new[] { "mission-frontier", "mission-mines" });

            return new AssetSet
            {
                Items = new[] { potion, sword, shield, crystal, meat, relic },
                Missions = new[] { frontier, forge, mine },
                Nara = nara,
                Blacksmith = blacksmith,
                Merchant = merchant,
                Healer = healer,
                Guard = guard,
                Explorer = explorer,
                Lobo = lobo,
                Golem = golem,
                MiniBoss = boss
            };
        }

        private static void BuildNpc(string objectName, GridPosition position, H11NpcDefinition definition,
            H11WorldRuntime world, bool merchant, H11ItemDefinitionAsset[] stock)
        {
            var npc = FindOrCreate(objectName);
            npc.transform.position = GreyboxWorldCoordinates.ToWorld(position, -0.25f);
            if (merchant)
            {
                var controller = GetOrAdd<H11MerchantController>(npc);
                controller.Configure(definition, world, ProjectConstants.H11NpcInteractionRange);
                controller.ConfigureStock(stock);
            }
            else
            {
                GetOrAdd<H11NpcController>(npc).Configure(definition, world,
                    ProjectConstants.H11NpcInteractionRange);
            }

            if (objectName != "Nara_Velaquieta")
            {
                BuildColoredVisual(npc.transform, "NPC_Visual", new Color(0.2f, 0.7f, 0.95f, 1f),
                    new Vector2(0.55f, 0.75f), ProjectLayers.Enemy);
            }

            var label = FindOrCreateTextMesh(npc.transform, "H11_Nameplate");
            label.text = definition.displayName;
            label.color = Color.white;
            label.transform.localPosition = new Vector3(0f, 0.65f, -0.2f);
            label.characterSize = 0.045f;
        }

        private static void BuildZones(H11WorldRuntime world)
        {
            var root = FindOrCreate("H11_WorldZones");
            var zones = new[]
            {
                new ZoneData("Bastion", new GridPosition(4, 14), new Vector2(4.2f, 1.8f), new Color(0.22f, 0.35f, 0.6f, 0.35f)),
                new ZoneData("Forest", new GridPosition(13, 7), new Vector2(3.6f, 1.8f), new Color(0.15f, 0.55f, 0.28f, 0.4f)),
                new ZoneData("Road", new GridPosition(18, 9), new Vector2(3.4f, 1.3f), new Color(0.72f, 0.52f, 0.2f, 0.4f)),
                new ZoneData("Mines", new GridPosition(23, 13), new Vector2(3.6f, 1.8f), new Color(0.3f, 0.3f, 0.38f, 0.5f)),
                new ZoneData("CaveEntrance", new GridPosition(27, 10), new Vector2(3.4f, 1.8f), new Color(0.36f, 0.18f, 0.48f, 0.45f))
            };

            foreach (var zone in zones)
            {
                var zoneObject = FindOrCreateChild(root.transform, "H11_Zone_" + zone.Id);
                zoneObject.transform.position = GreyboxWorldCoordinates.ToWorld(zone.Position, 0.25f);
                BuildColoredVisual(zoneObject.transform, "ZoneVisual", zone.Color, zone.Size, ProjectLayers.WorldGround);
                var collider = zoneObject.GetComponent<BoxCollider2D>();
                if (collider == null)
                {
                    collider = zoneObject.AddComponent<BoxCollider2D>();
                }
                collider.isTrigger = true;
                collider.size = zone.Size;
                collider.offset = Vector2.zero;
                GetOrAdd<H11ZoneTrigger>(zoneObject).Configure(zone.Id, world);
                var label = FindOrCreateTextMesh(zoneObject.transform, "H11_ZoneLabel");
                label.text = zone.Id;
                label.color = new Color(1f, 1f, 1f, 0.9f);
                label.characterSize = 0.05f;
                label.transform.localPosition = new Vector3(0f, 0.25f, -0.3f);
            }
        }

        private static H11EnemyController BuildEnemy(string name, GridPosition position, H11EnemyDefinitionAsset definition,
            H11WorldRuntime world, Transform player)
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
            collider.isTrigger = false;
            BuildColoredVisual(enemy.transform, "Enemy_Visual", definition.combatantKind == Lumbre.Game.Domain.Events.CombatantKind.Golem
                ? new Color(0.45f, 0.48f, 0.55f, 1f)
                : definition.combatantKind == Lumbre.Game.Domain.Events.CombatantKind.MiniBoss
                    ? new Color(0.72f, 0.22f, 0.7f, 1f)
                    : new Color(0.7f, 0.75f, 0.25f, 1f),
                new Vector2(0.72f, 0.72f), ProjectLayers.Enemy);
            var health = GetOrAdd<H4CombatHealth>(enemy);
            health.ConfigureMaxHealth(definition.maxHealth);
            var attacker = GetOrAdd<H4BasicAttacker>(enemy);
            attacker.Configure(definition.damage, definition.attackCooldown, definition.enemyId + "-attack");
            GetOrAdd<H4CombatFeedback>(enemy);
            var controller = GetOrAdd<H11EnemyController>(enemy);
            controller.Configure(definition, player, health, attacker);
            var bridge = GetOrAdd<H11EnemyEventBridge>(enemy);
            bridge.Configure(controller, world, definition.lootTable);
            var label = FindOrCreateTextMesh(enemy.transform, "H11_Nameplate");
            label.text = definition.displayName;
            label.color = Color.white;
            label.characterSize = 0.04f;
            label.transform.localPosition = new Vector3(0f, 0.52f, -0.2f);
            return controller;
        }

        private static void BuildRespawnPool(H11EnemyController[] enemies)
        {
            var poolObject = FindOrCreate("H11_EnemyRespawnPool");
            var pool = GetOrAdd<H11EnemyRespawnPool>(poolObject);
            pool.Configure(ProjectConstants.H11EnemyRespawnSeconds, enemies?.Length ?? 1, enemies);
        }

        private static void BuildHud(H11WorldRuntime world, H11PlayerInteractionController interaction)
        {
            var canvas = GameObject.Find("H3_MobileControls")?.GetComponent<Canvas>();
            if (canvas == null)
            {
                throw new InvalidOperationException("Sprint 2 requires H3_MobileControls.");
            }

            RemoveDuplicateUi(canvas.transform, "H11_RpgHud");
            var root = FindOrCreateUi("H11_RpgHud", canvas.transform);
            RemoveLegacyHudChild(root.transform, "InventoryPanel");
            RemoveLegacyHudChild(root.transform, "InventoryButton");
            RemoveLegacyHudChild(root.transform, "BuyButton");
            RemoveLegacyHudChild(root.transform, "SellButton");
            RemoveLegacyHudChild(root.transform, "EquipButton");
            var gold = CreateText(root.transform, "Gold", "Oro  25", 22, new Vector2(24f, -24f),
                new Vector2(240f, 44f), TextAnchor.MiddleLeft, new Color(1f, 0.86f, 0.25f, 1f));
            var missionPanel = CreatePanel(root.transform, "MissionPanel", new Vector2(24f, -82f),
                new Vector2(440f, 155f), new Color(0.02f, 0.08f, 0.12f, 0.85f));
            var missions = CreateText(missionPanel.transform, "Missions", "MISIONES", 16,
                new Vector2(14f, -12f), new Vector2(410f, 130f), TextAnchor.UpperLeft,
                Color.white);
            var oldStatus = root.transform.Find("Status");
            if (oldStatus != null)
            {
                oldStatus.name = "H11_Status";
            }

            var status = CreateText(root.transform, "H11_Status", "", 16, new Vector2(0f, 125f),
                new Vector2(700f, 42f), TextAnchor.MiddleCenter, Color.white);
            var operationsPanel = CreatePanel(root.transform, "OperationsPanel", new Vector2(24f, -250f),
                new Vector2(540f, 310f), new Color(0.02f, 0.06f, 0.1f, 0.96f));
            operationsPanel.SetActive(false);
            var inventoryPanel = CreatePanel(operationsPanel.transform, "InventoryPanel", new Vector2(12f, -12f),
                new Vector2(516f, 220f), new Color(0.02f, 0.06f, 0.1f, 0.95f));
            var inventory = CreateText(inventoryPanel.transform, "Inventory", "INVENTARIO", 16,
                new Vector2(14f, -12f), new Vector2(488f, 195f), TextAnchor.UpperLeft, Color.white);
            inventoryPanel.SetActive(false);

            var menuButton = CreateButton(root.transform, "OperationsButton", "MENÚ",
                new Vector2(24f, 132f), new Vector2(128f, 44f), new Color(0.12f, 0.32f, 0.52f, 0.95f));
            var inventoryButton = CreateButton(operationsPanel.transform, "InventoryButton", "INVENTARIO",
                new Vector2(12f, 12f), new Vector2(132f, 42f), new Color(0.12f, 0.32f, 0.52f, 0.95f));
            var buyButton = CreateButton(operationsPanel.transform, "BuyButton", "COMPRAR",
                new Vector2(152f, 12f), new Vector2(112f, 42f), new Color(0.16f, 0.45f, 0.25f, 0.95f));
            var sellButton = CreateButton(operationsPanel.transform, "SellButton", "VENDER",
                new Vector2(274f, 12f), new Vector2(112f, 42f), new Color(0.45f, 0.3f, 0.16f, 0.95f));
            var equipButton = CreateButton(operationsPanel.transform, "EquipButton", "EQUIPAR",
                new Vector2(396f, 12f), new Vector2(118f, 42f), new Color(0.24f, 0.28f, 0.5f, 0.95f));
            var consumeButton = CreateButton(operationsPanel.transform, "ConsumeButton", "USAR",
                new Vector2(12f, 62f), new Vector2(132f, 42f), new Color(0.2f, 0.48f, 0.32f, 0.95f));
            var craftButton = CreateButton(operationsPanel.transform, "CraftButton", "CRAFT",
                new Vector2(152f, 62f), new Vector2(112f, 42f), new Color(0.45f, 0.26f, 0.12f, 0.95f));
            var hud = GetOrAdd<H11RpgHud>(root);
            hud.Configure(world, interaction, gold, missions, inventory, status, inventoryPanel, operationsPanel);
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(hud.ToggleOperations);
            inventoryButton.onClick.RemoveAllListeners();
            inventoryButton.onClick.AddListener(hud.ToggleInventory);
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(hud.TryBuyNearby);
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(hud.TrySellNearby);
            equipButton.onClick.RemoveAllListeners();
            equipButton.onClick.AddListener(hud.TryEquipFirstAvailable);
            consumeButton.onClick.RemoveAllListeners();
            consumeButton.onClick.AddListener(hud.TryConsumeFirstAvailable);
            craftButton.onClick.RemoveAllListeners();
            craftButton.onClick.AddListener(hud.TryCraftFirstRecipe);
        }

        private static H11NpcDefinition CreateNpc(string fileName, string id, string displayName,
            H11NpcRole role, string dialogue, string[] missions)
        {
            var asset = LoadOrCreate<H11NpcDefinition>(fileName);
            asset.npcId = id;
            asset.displayName = displayName;
            asset.role = role;
            asset.dialogue = dialogue;
            asset.missionIds = missions;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11ItemDefinitionAsset CreateItem(string fileName, string id, string displayName,
            ItemCategory category, ItemRarity rarity, int maxStack, int equipmentSlot,
            int buyPrice, int sellPrice, string description)
        {
            var asset = LoadOrCreate<H11ItemDefinitionAsset>(fileName);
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

        private static H11LootTableAsset CreateLoot(string fileName, LootAssetEntry[] entries)
        {
            var asset = LoadOrCreate<H11LootTableAsset>(fileName);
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

        private static H11EnemyDefinitionAsset CreateEnemy(string fileName, string id, string displayName,
            Lumbre.Game.Domain.Events.CombatantKind kind, int health, int damage, float speed,
            float detection, float range, float cooldown, H11LootTableAsset loot)
        {
            var asset = LoadOrCreate<H11EnemyDefinitionAsset>(fileName);
            asset.enemyId = id;
            asset.displayName = displayName;
            asset.combatantKind = kind;
            asset.maxHealth = health;
            asset.damage = damage;
            asset.movementSpeed = speed;
            asset.detectionRange = detection;
            asset.attackRange = range;
            asset.attackCooldown = cooldown;
            asset.lootTable = loot;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static H11MissionDefinitionAsset CreateMission(string fileName, string id, string title,
            string description, MissionObjectiveAssetData[] objectives, int experience, int gold, string itemId)
        {
            var asset = LoadOrCreate<H11MissionDefinitionAsset>(fileName);
            asset.missionId = id;
            asset.title = title;
            asset.description = description;
            asset.experienceReward = experience;
            asset.goldReward = gold;
            asset.rewardItemId = itemId;
            var result = new H11MissionObjectiveAsset[objectives.Length];
            for (var index = 0; index < objectives.Length; index++)
            {
                result[index] = new H11MissionObjectiveAsset
                {
                    type = objectives[index].Type,
                    targetId = objectives[index].TargetId,
                    requiredAmount = objectives[index].RequiredAmount
                };
            }

            asset.objectives = result;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static T LoadOrCreate<T>(string fileName) where T : ScriptableObject
        {
            var path = AssetRoot + "/" + fileName;
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null && File.Exists(path))
            {
                // Recover only assets generated by this builder when a failed
                // domain refresh left a missing script reference behind.
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            }

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                asset.name = Path.GetFileNameWithoutExtension(fileName);
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static void ValidateAsset<T>(string fileName) where T : UnityEngine.Object
        {
            if (AssetDatabase.LoadAssetAtPath<T>(AssetRoot + "/" + fileName) == null)
            {
                throw new InvalidOperationException("Missing Sprint 2 asset: " + fileName);
            }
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
            return component ?? gameObject.AddComponent<T>();
        }

        private static void BuildColoredVisual(Transform parent, string name, Color color,
            Vector2 size, int layer)
        {
            var visual = FindOrCreateChild(parent, name);
            if (visual.GetComponent<MeshFilter>() == null)
            {
                UnityEngine.Object.DestroyImmediate(visual);
                visual = GameObject.CreatePrimitive(PrimitiveType.Quad);
                visual.name = name;
                visual.transform.SetParent(parent, false);
            }

            visual.layer = layer;
            visual.transform.localPosition = new Vector3(0f, 0f, -0.1f);
            visual.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = visual.GetComponent<MeshRenderer>();
            var safeShader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
            if (renderer.sharedMaterial == null
                || renderer.sharedMaterial.shader == null
                || renderer.sharedMaterial.shader.name != "Sprites/Default")
            {
                renderer.sharedMaterial = new Material(safeShader);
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

            var textMesh = child.GetComponent<TextMesh>();
            if (textMesh == null)
            {
                child = new GameObject(name + "_Text", typeof(TextMesh)).transform;
                child.SetParent(parent, false);
                textMesh = child.GetComponent<TextMesh>();
            }

            return textMesh;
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

        private static void RemoveDuplicateUi(Transform parent, string name)
        {
            var matches = parent.GetComponentsInChildren<Transform>(true);
            var kept = false;
            foreach (var match in matches)
            {
                if (match == null || match == parent || match.name != name)
                {
                    continue;
                }

                if (!kept)
                {
                    kept = true;
                    continue;
                }

                UnityEngine.Object.DestroyImmediate(match.gameObject);
            }
        }

        private static void RemoveLegacyHudChild(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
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
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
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
            var rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var text = GetOrAdd<Text>(textObject);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.alignment = anchor;
            text.color = color;
            text.text = content;
            text.raycastTarget = false;
            var outline = GetOrAdd<Outline>(textObject);
            outline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            outline.effectDistance = new Vector2(1f, -1f);
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label,
            Vector2 position, Vector2 size, Color color)
        {
            var buttonObject = FindOrCreateUi(name, parent);
            var rect = buttonObject.GetComponent<RectTransform>();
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
            var labelText = CreateText(buttonObject.transform, "Label", label, 15, Vector2.zero,
                size, TextAnchor.MiddleCenter, Color.white);
            labelText.raycastTarget = false;
            return button;
        }

        private readonly struct LootAssetEntry
        {
            public LootAssetEntry(string itemId, int quantity, float probability)
            {
                ItemId = itemId;
                Quantity = quantity;
                Probability = probability;
            }

            public string ItemId { get; }
            public int Quantity { get; }
            public float Probability { get; }
        }

        private readonly struct MissionObjectiveAssetData
        {
            public MissionObjectiveAssetData(Lumbre.Game.Domain.World.MissionObjectiveType type,
                string targetId, int requiredAmount)
            {
                Type = type;
                TargetId = targetId;
                RequiredAmount = requiredAmount;
            }

            public Lumbre.Game.Domain.World.MissionObjectiveType Type { get; }
            public string TargetId { get; }
            public int RequiredAmount { get; }
        }

        private readonly struct ZoneData
        {
            public ZoneData(string id, GridPosition position, Vector2 size, Color color)
            {
                Id = id;
                Position = position;
                Size = size;
                Color = color;
            }

            public string Id { get; }
            public GridPosition Position { get; }
            public Vector2 Size { get; }
            public Color Color { get; }
        }

        private sealed class AssetSet
        {
            public H11ItemDefinitionAsset[] Items;
            public H11MissionDefinitionAsset[] Missions;
            public H11NpcDefinition Nara;
            public H11NpcDefinition Blacksmith;
            public H11NpcDefinition Merchant;
            public H11NpcDefinition Healer;
            public H11NpcDefinition Guard;
            public H11NpcDefinition Explorer;
            public H11EnemyDefinitionAsset Lobo;
            public H11EnemyDefinitionAsset Golem;
            public H11EnemyDefinitionAsset MiniBoss;
        }
    }
}
