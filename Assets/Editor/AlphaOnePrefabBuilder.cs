using System;
using System.IO;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.Player;
using Lumbre.Game.Domain.Constants;
using UnityEditor;
using UnityEngine;

namespace Lumbre.Game.Editor
{
    /// <summary>
    /// Creates the reusable production-facing prefab vocabulary for Alpha 1.0.
    /// Prefabs store only component configuration; runtime references are rebuilt
    /// by the corresponding composition roots when a scene is loaded.
    /// </summary>
    internal static class AlphaOnePrefabBuilder
    {
        private const string PrefabFolder = "Assets/Game/AlphaOne/Prefabs";

        public static void Build(AlphaOneContentCatalog catalog)
        {
            EnsureFolder(PrefabFolder);
            SavePrefab("Player", CreatePlayer());
            SavePrefab("NPC", CreateNpc());
            SavePrefab("Enemy", CreateEnemy());
            SavePrefab("Boss", CreateBoss());
            SavePrefab("Loot", CreateLoot());
            SavePrefab("Chest", CreateChest());
            SavePrefab("ResourceNode", CreateResourceNode());
            SavePrefab("Portal", CreatePortal());
            SavePrefab("Checkpoint", CreateCheckpoint());
            SavePrefab("Shop", CreateShop());
            SavePrefab("QuestMarker", CreateQuestMarker());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static GameObject CreatePlayer()
        {
            var root = CreateRoot("Player");
            root.tag = "Player";
            root.layer = ProjectLayers.Player;
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            root.AddComponent<CircleCollider2D>().radius = 0.24f;
            var input = root.AddComponent<H3PlayerInputReader>();
            var movement = root.AddComponent<AlphaOnePlayerController>();
            movement.Configure(input, null, 3.2f);
            var health = root.AddComponent<H4CombatHealth>();
            health.ConfigureMaxHealth(160);
            var attacker = root.AddComponent<H4BasicAttacker>();
            attacker.Configure(25, 0.55f, "alpha-one-basic");
            var combat = root.AddComponent<H4PlayerCombatController>();
            combat.Configure(input, attacker, health, 1 << ProjectLayers.Enemy, 1.6f);
            var feedback = root.AddComponent<H4BAbilityFeedback>();
            var abilities = root.AddComponent<H4BPlayerAbilityController>();
            abilities.Configure(input, combat, health, feedback, 1 << ProjectLayers.Enemy);
            root.AddComponent<H10PlayerActionStateController>();
            root.AddComponent<AlphaOneInteractionController>();
            var renderer = root.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 20;
            var classVisual = root.AddComponent<AlphaOneClassVisual>();
            classVisual.Configure(
                AlphaOneArtBuilder.GetActorSprite("guardian", new Color(0.12f, 0.32f, 0.58f), new Color(0.95f, 0.58f, 0.16f)),
                AlphaOneArtBuilder.GetActorSprite("ranger", new Color(0.16f, 0.48f, 0.28f), new Color(0.92f, 0.8f, 0.28f)),
                AlphaOneArtBuilder.GetActorSprite("arcanist", new Color(0.32f, 0.18f, 0.62f), new Color(0.35f, 0.8f, 0.95f)),
                AlphaOneArtBuilder.GetActorSprite("stalker", new Color(0.2f, 0.2f, 0.3f), new Color(0.76f, 0.22f, 0.42f)),
                renderer);
            return root;
        }

        private static GameObject CreateNpc()
        {
            var root = CreateRoot("NPC");
            root.layer = ProjectLayers.Player;
            root.AddComponent<CircleCollider2D>().isTrigger = true;
            root.GetComponent<CircleCollider2D>().radius = 0.2f;
            root.AddComponent<H11NpcController>();
            root.AddComponent<AlphaOneNpcActor>();
            AddVisual(root.transform, "npc-0", new Color(0.16f, 0.44f, 0.68f), Color.white, 18, 0.8f);
            return root;
        }

        private static GameObject CreateEnemy()
        {
            return CreateCombatant("Enemy", 60, 12, "alpha-one-enemy", 0.28f,
                ProjectLayers.Enemy, "enemy_mordeluz", new Color(0.62f, 0.22f, 0.18f), 0.9f);
        }

        private static GameObject CreateBoss()
        {
            return CreateCombatant("Boss", 260, 30, "alpha-one-boss", 0.48f,
                ProjectLayers.Enemy, "boss_soberano_de_nacar", new Color(0.75f, 0.14f, 0.22f), 1.6f);
        }

        private static GameObject CreateCombatant(string name, int maxHealth, int damage, string source,
            float colliderRadius, int layer, string visualKind, Color main, float visualScale)
        {
            var root = CreateRoot(name);
            root.layer = layer;
            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            root.AddComponent<CircleCollider2D>().radius = colliderRadius;
            var health = root.AddComponent<H4CombatHealth>();
            health.ConfigureMaxHealth(maxHealth);
            var attacker = root.AddComponent<H4BasicAttacker>();
            attacker.Configure(damage, 1f, source);
            var controller = root.AddComponent<H11EnemyController>();
            controller.Configure(null, null, health, attacker);
            root.AddComponent<H11EnemyEventBridge>();
            root.AddComponent<AlphaOneEnemyRewardBridge>();
            root.AddComponent<H4CombatFeedback>();
            AddVisual(root.transform, visualKind, main, new Color(1f, 0.72f, 0.22f), 16, visualScale);
            return root;
        }

        private static GameObject CreateLoot()
        {
            var root = CreateRoot("Loot");
            root.layer = ProjectLayers.PlayerRespawn;
            root.AddComponent<CircleCollider2D>().isTrigger = true;
            AddVisual(root.transform, "crystal", new Color(0.18f, 0.65f, 0.9f), Color.white, 12, 0.55f);
            return root;
        }

        private static GameObject CreateChest()
        {
            var root = CreateRoot("Chest");
            root.layer = ProjectLayers.PlayerRespawn;
            root.AddComponent<CircleCollider2D>().isTrigger = true;
            root.GetComponent<CircleCollider2D>().radius = 0.9f;
            root.AddComponent<AlphaOneChest>();
            AddVisual(root.transform, "chest", new Color(0.47f, 0.25f, 0.09f),
                new Color(1f, 0.68f, 0.18f), 10, 0.75f);
            return root;
        }

        private static GameObject CreateResourceNode()
        {
            var root = CreateRoot("ResourceNode");
            root.layer = ProjectLayers.PlayerRespawn;
            root.AddComponent<CircleCollider2D>().isTrigger = true;
            root.GetComponent<CircleCollider2D>().radius = 0.9f;
            root.AddComponent<AlphaOneResourceNode>();
            AddVisual(root.transform, "crystal", new Color(0.16f, 0.6f, 0.86f), Color.white, 9, 0.8f);
            return root;
        }

        private static GameObject CreatePortal()
        {
            var root = CreateRoot("Portal");
            root.layer = ProjectLayers.PlayerRespawn;
            root.AddComponent<BoxCollider2D>().isTrigger = true;
            root.GetComponent<BoxCollider2D>().size = new Vector2(1.4f, 1.4f);
            root.AddComponent<AlphaOnePortal>();
            AddVisual(root.transform, "portal", new Color(0.46f, 0.15f, 0.72f),
                new Color(0.3f, 0.8f, 0.95f), 14, 1.1f);
            return root;
        }

        private static GameObject CreateCheckpoint()
        {
            var root = CreateRoot("Checkpoint");
            root.layer = ProjectLayers.PlayerRespawn;
            root.AddComponent<CircleCollider2D>().isTrigger = true;
            root.GetComponent<CircleCollider2D>().radius = 0.75f;
            root.AddComponent<AlphaOneCheckpointActor>();
            AddVisual(root.transform, "checkpoint", new Color(1f, 0.65f, 0.2f), Color.white, 12, 0.9f);
            return root;
        }

        private static GameObject CreateShop()
        {
            var root = CreateNpc();
            root.name = "Shop";
            var actor = root.GetComponent<AlphaOneNpcActor>();
            actor.Configure(null, "Comerciante", true);
            return root;
        }

        private static GameObject CreateQuestMarker()
        {
            var root = CreateRoot("QuestMarker");
            root.layer = ProjectLayers.PlayerUi;
            AddVisual(root.transform, "marker", new Color(1f, 0.72f, 0.18f), Color.white, 25, 0.55f);
            return root;
        }

        private static GameObject CreateRoot(string name)
        {
            var root = new GameObject(name);
            root.transform.position = Vector3.zero;
            return root;
        }

        private static void AddVisual(Transform parent, string kind, Color main, Color accent,
            int sortingOrder, float scale)
        {
            var visual = new GameObject("Visual_" + kind);
            visual.transform.SetParent(parent, false);
            visual.transform.localScale = Vector3.one * scale;
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = kind.StartsWith("npc-", StringComparison.OrdinalIgnoreCase)
                || kind.StartsWith("enemy_", StringComparison.OrdinalIgnoreCase)
                || kind.StartsWith("boss_", StringComparison.OrdinalIgnoreCase)
                ? AlphaOneArtBuilder.GetActorSprite(kind, main, accent)
                : AlphaOneArtBuilder.GetPropSprite(kind, main, accent);
            renderer.sortingOrder = sortingOrder;
        }

        private static void SavePrefab(string name, GameObject source)
        {
            var path = PrefabFolder + "/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(source, path);
            UnityEngine.Object.DestroyImmediate(source);
        }

        private static void EnsureFolder(string folder)
        {
            var absolute = Path.Combine(Directory.GetCurrentDirectory(), folder);
            Directory.CreateDirectory(absolute);
            AssetDatabase.Refresh();
        }
    }
}
