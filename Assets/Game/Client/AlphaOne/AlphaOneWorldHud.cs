using System.Collections.Generic;
using System.Text;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.World;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneWorldHud : MonoBehaviour
    {
        public static AlphaOneWorldHud Active { get; private set; }

        [System.NonSerialized] private Text statusText;
        [System.NonSerialized] private Text questText;
        [System.NonSerialized] private Text bossText;
        [System.NonSerialized] private GameObject overlay;
        [System.NonSerialized] private Text overlayText;
        [System.NonSerialized] private AlphaOneContentCatalog catalog;
        [System.NonSerialized] private AlphaOneNpcActor shopNpc;

        public static AlphaOneWorldHud Shared => Active;

        private void Awake()
        {
            Active = this;
            catalog = AlphaOneWorldCompositionRoot.Active?.Catalog
                ?? FindFirstObjectByType<AlphaOneWorldCompositionRoot>()?.Catalog;
            BuildUi();
        }

        private void Update()
        {
            var session = AlphaOneSessionRuntime.Ensure();
            var health = GameObject.FindWithTag("Player")?.GetComponent<H4CombatHealth>();
            var scene = AlphaOneSceneRuntime.Active;
            statusText.text = $"{session.PlayerName}  ·  Nv {session.Level}  ·  ♥ {health?.CurrentHealth ?? 100}/{health?.MaxHealth ?? 100}  ·  ◈ {session.Gold}";
            questText.text = BuildQuestText(scene);

            var boss = FindFirstBoss();
            bossText.text = boss == null ? string.Empty : $"{boss.Definition.displayName}  ♥ {boss.Health.CurrentHealth}/{boss.Health.MaxHealth}";
        }

        public void ToggleInventory()
        {
            ShowOverlay(BuildInventoryText(), "Inventario");
        }

        public void ToggleWorldMap()
        {
            var unlocked = AlphaOneSessionRuntime.Ensure().Data.unlockedScenes;
            var builder = new StringBuilder("Regiones descubiertas:\n\n");
            foreach (var scene in unlocked)
            {
                builder.AppendLine("• " + scene.Replace("World_", string.Empty).Replace("Dungeon_", "Mazmorra "));
            }

            ShowOverlay(builder.ToString(), "Mapa mundial");
        }

        public void OpenShop(AlphaOneNpcActor npc)
        {
            shopNpc = npc;
            var builder = new StringBuilder("Compra suministros para continuar la expedición.\n\n");
            if (catalog?.items != null)
            {
                var shown = 0;
                foreach (var item in catalog.items)
                {
                    if (item == null || item.category == Lumbre.Game.Domain.Inventory.ItemCategory.Currency)
                    {
                        continue;
                    }

                    builder.AppendLine($"{item.displayName}  ·  {item.buyPrice} oro");
                    shown++;
                    if (shown >= 5)
                    {
                        break;
                    }
                }
            }

            ShowOverlay(builder.ToString(), npc == null ? "Tienda" : npc.DisplayName);
        }

        public void BuyFirstItem()
        {
            if (catalog?.items == null)
            {
                return;
            }

            foreach (var item in catalog.items)
            {
                if (item != null && item.category != Lumbre.Game.Domain.Inventory.ItemCategory.Currency
                    && AlphaOneSessionRuntime.Ensure().TrySpendGold(item.buyPrice))
                {
                    if (AlphaOneSessionRuntime.Ensure().TryAddItem(item.itemId))
                    {
                        AlphaOneSessionRuntime.Ensure().Save();
                        ShowOverlay(BuildInventoryText(), "Compra realizada");
                        return;
                    }

                    AlphaOneSessionRuntime.Ensure().AddGold(item.buyPrice);
                }
            }
        }

        public void EquipFirstItem()
        {
            var session = AlphaOneSessionRuntime.Ensure();
            foreach (var itemId in session.Inventory)
            {
                var item = catalog?.FindItem(itemId);
                if (item == null || item.equipmentSlot < 0)
                {
                    continue;
                }

                session.Equip(itemId);
                session.Save();
                ShowOverlay(BuildInventoryText(), "Equipo actualizado");
                return;
            }

            ShowOverlay(BuildInventoryText(), "No hay equipo disponible");
        }

        public void SellFirstItem()
        {
            var session = AlphaOneSessionRuntime.Ensure();
            foreach (var itemId in session.Inventory)
            {
                var item = catalog?.FindItem(itemId);
                if (item == null || item.sellPrice <= 0 || !session.TryRemoveItem(itemId))
                {
                    continue;
                }

                session.AddGold(item.sellPrice);
                session.Save();
                ShowOverlay(BuildInventoryText(), "Venta realizada");
                return;
            }

            ShowOverlay(BuildInventoryText(), "No hay objetos vendibles");
        }

        public void CraftFirstRecipe()
        {
            if (catalog?.recipes == null)
            {
                return;
            }

            foreach (var recipe in catalog.recipes)
            {
                if (recipe != null && AlphaOneSessionRuntime.Ensure().TryCraft(recipe))
                {
                    AlphaOneSessionRuntime.Ensure().Save();
                    ShowOverlay(BuildInventoryText(), "Objeto fabricado: " + recipe.displayName);
                    return;
                }
            }

            ShowOverlay(BuildInventoryText(), "Faltan materiales para fabricar");
        }

        public void TogglePause()
        {
            var paused = Time.timeScale > 0.01f;
            Time.timeScale = paused ? 0f : 1f;
            ShowOverlay(paused ? "La expedición está en pausa." : "La expedición continúa.",
                paused ? "Pausa" : "Regreso");
        }

        private void ShowOverlay(string message, string title)
        {
            overlayText.text = title + "\n\n" + message;
            overlay.SetActive(true);
        }

        private void HideOverlay()
        {
            overlay.SetActive(false);
            if (Time.timeScale <= 0.01f)
            {
                Time.timeScale = 1f;
            }
        }

        private string BuildInventoryText()
        {
            var session = AlphaOneSessionRuntime.Ensure();
            var builder = new StringBuilder($"Oro: {session.Gold}\nCapacidad: {session.Inventory.Count}/{session.InventoryCapacity}\n\n");
            if (session.Inventory.Count == 0)
            {
                builder.Append("La bolsa está vacía.");
            }
            else
            {
                foreach (var itemId in session.Inventory)
                {
                    var item = catalog?.FindItem(itemId);
                    builder.AppendLine("• " + (item == null ? itemId : item.displayName));
                }
            }

            builder.Append("\nEquipado: ");
            builder.Append(session.Equipped.Count == 0 ? "ninguno" : string.Join(", ", session.Equipped));
            return builder.ToString();
        }

        private string BuildQuestText(AlphaOneSceneRuntime scene)
        {
            var world = FindFirstObjectByType<H11WorldRuntime>();
            if (world?.MissionLog != null)
            {
                foreach (var mission in world.MissionLog.Snapshots)
                {
                    if (mission.State != MissionLogState.Active && mission.State != MissionLogState.ReadyToTurnIn)
                    {
                        continue;
                    }

                    var progress = mission.Objectives.Count == 0
                        ? string.Empty
                        : $" {mission.Objectives[0].Current}/{mission.Objectives[0].Required}";
                    var state = mission.State == MissionLogState.ReadyToTurnIn ? " · Entregar" : string.Empty;
                    return "Misión: " + mission.Title + progress + state;
                }
            }

            return scene == null ? "Explora el mundo" : scene.DisplayName + " · sin misión activa";
        }

        private H11EnemyController FindFirstBoss()
        {
            foreach (var enemy in FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None))
            {
                if (enemy != null && enemy.Definition != null && enemy.Definition.isBoss
                    && enemy.Health != null && enemy.Health.IsAlive)
                {
                    return enemy;
                }
            }

            return null;
        }

        private void BuildUi()
        {
            var canvasObject = new GameObject("AlphaOne_HUD");
            canvasObject.layer = Lumbre.Game.Domain.Constants.ProjectLayers.PlayerUi;
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            var safeAreaObject = new GameObject("SafeAreaRoot");
            safeAreaObject.transform.SetParent(canvasObject.transform, false);
            var safeAreaRect = safeAreaObject.AddComponent<RectTransform>();
            safeAreaRect.anchorMin = Vector2.zero;
            safeAreaRect.anchorMax = Vector2.one;
            safeAreaRect.offsetMin = Vector2.zero;
            safeAreaRect.offsetMax = Vector2.zero;
            safeAreaObject.AddComponent<AlphaOneSafeArea>();
            var uiRoot = safeAreaObject.transform;

            statusText = CreateText(uiRoot, "Status", new Vector2(0.03f, 0.9f),
                new Vector2(0.55f, 0.98f), 24, Color.white);
            questText = CreateText(uiRoot, "Quest", new Vector2(0.31f, 0.9f),
                new Vector2(0.7f, 0.98f), 22, new Color(1f, 0.82f, 0.4f, 1f));
            bossText = CreateText(uiRoot, "Boss", new Vector2(0.28f, 0.82f),
                new Vector2(0.72f, 0.89f), 24, new Color(1f, 0.35f, 0.28f, 1f));
            bossText.alignment = TextAnchor.MiddleCenter;

            CreateButton(uiRoot, "Bag", "BOLSA", new Vector2(0.8f, 0.91f),
                new Vector2(0.88f, 0.98f), ToggleInventory);
            CreateButton(uiRoot, "Map", "MAPA", new Vector2(0.89f, 0.91f),
                new Vector2(0.96f, 0.98f), ToggleWorldMap);
            CreateButton(uiRoot, "Pause", "Ⅱ", new Vector2(0.95f, 0.91f),
                new Vector2(0.99f, 0.98f), TogglePause);

            var joystickBase = CreatePanel(uiRoot, "Joystick", new Vector2(0.04f, 0.06f),
                new Vector2(0.18f, 0.27f), new Color(0.08f, 0.13f, 0.2f, 0.65f));
            var joystickHandle = CreatePanel(joystickBase.transform, "Handle", new Vector2(0.25f, 0.25f),
                new Vector2(0.75f, 0.75f), new Color(0.3f, 0.72f, 0.9f, 0.85f));
            var stick = joystickHandle.AddComponent<OnScreenStick>();
            stick.controlPath = "<Gamepad>/leftStick";
            stick.movementRange = 72f;

            CreateActionButton(uiRoot, "Attack", "ATK", new Vector2(0.84f, 0.08f),
                new Vector2(0.96f, 0.22f), "<Gamepad>/buttonSouth", new Color(0.75f, 0.18f, 0.14f, 0.9f));
            CreateActionButton(uiRoot, "Defense", "DEF", new Vector2(0.72f, 0.08f),
                new Vector2(0.82f, 0.18f), "<Gamepad>/buttonWest", new Color(0.18f, 0.4f, 0.72f, 0.9f));
            CreateActionButton(uiRoot, "Area", "AOE", new Vector2(0.68f, 0.2f),
                new Vector2(0.78f, 0.3f), "<Gamepad>/buttonEast", new Color(0.7f, 0.24f, 0.68f, 0.9f));

            overlay = CreatePanel(uiRoot, "Overlay", new Vector2(0.22f, 0.2f),
                new Vector2(0.78f, 0.8f), new Color(0.025f, 0.045f, 0.075f, 0.97f));
            overlayText = CreateText(overlay.transform, "OverlayText", new Vector2(0.04f, 0.16f),
                new Vector2(0.96f, 0.9f), 25, Color.white);
            CreateButton(overlay.transform, "Close", "CERRAR", new Vector2(0.38f, 0.04f),
                new Vector2(0.62f, 0.14f), HideOverlay);
            CreateButton(overlay.transform, "Equip", "EQUIPAR", new Vector2(0.03f, 0.04f),
                new Vector2(0.2f, 0.14f), EquipFirstItem);
            CreateButton(overlay.transform, "Buy", "COMPRAR", new Vector2(0.21f, 0.04f),
                new Vector2(0.37f, 0.14f), BuyFirstItem);
            CreateButton(overlay.transform, "Sell", "VENDER", new Vector2(0.63f, 0.04f),
                new Vector2(0.79f, 0.14f), SellFirstItem);
            CreateButton(overlay.transform, "Craft", "CREAR", new Vector2(0.8f, 0.04f),
                new Vector2(0.97f, 0.14f), CraftFirstRecipe);
            overlay.SetActive(false);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max,
            Color color)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = panel.AddComponent<Image>();
            image.color = color;
            var outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.24f, 0.55f, 0.78f, 0.7f);
            outline.effectDistance = new Vector2(1f, 1f);
            return panel;
        }

        private static Text CreateText(Transform parent, string name, Vector2 min, Vector2 max,
            int size, Color color)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            var rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(6f, 4f);
            rect.offsetMax = new Vector2(-6f, -4f);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 min,
            Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = CreatePanel(parent, name, min, max, new Color(0.1f, 0.25f, 0.36f, 0.95f));
            var button = buttonObject.AddComponent<Button>();
            button.onClick.AddListener(action);
            var labelText = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, 18, Color.white);
            labelText.text = label;
            labelText.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private static void CreateActionButton(Transform parent, string name, string label, Vector2 min,
            Vector2 max, string controlPath, Color color)
        {
            var buttonObject = CreatePanel(parent, name, min, max, color);
            var onScreen = buttonObject.AddComponent<OnScreenButton>();
            onScreen.controlPath = controlPath;
            var labelText = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, 22, Color.white);
            labelText.text = label;
            labelText.alignment = TextAnchor.MiddleCenter;
        }

        private void OnDestroy()
        {
            if (Active == this)
            {
                Active = null;
            }
        }
    }
}
