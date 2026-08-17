using System.Text;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.World;
using UnityEngine;
using UnityEngine.UI;

namespace Lumbre.Game.Client.UI
{
    public sealed class H11RpgHud : MonoBehaviour
    {
        [System.NonSerialized] private H11WorldRuntime worldRuntime;
        [System.NonSerialized] private H11PlayerInteractionController interactionController;
        [SerializeField] private Text goldText;
        [SerializeField] private Text missionText;
        [SerializeField] private Text inventoryText;
        [SerializeField] private Text statusText;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject operationsPanel;
        [System.NonSerialized] private Alpha09WorldRuntime alphaRuntime;
        private float _nextRefresh;

        public void Configure(H11WorldRuntime runtime, H11PlayerInteractionController interaction,
            Text gold, Text missions, Text inventory, Text status, GameObject inventoryRoot)
        {
            Configure(runtime, interaction, gold, missions, inventory, status, inventoryRoot, null);
        }

        public void Configure(H11WorldRuntime runtime, H11PlayerInteractionController interaction,
            Text gold, Text missions, Text inventory, Text status, GameObject inventoryRoot,
            GameObject operationsRoot)
        {
            worldRuntime = runtime;
            interactionController = interaction;
            goldText = gold;
            missionText = missions;
            inventoryText = inventory;
            statusText = status;
            inventoryPanel = inventoryRoot;
            operationsPanel = operationsRoot;
            if (UnityEngine.Application.isPlaying)
            {
                Refresh();
            }
        }

        public void ToggleInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
                Refresh();
            }
        }

        public void ConfigureCrafting(Alpha09WorldRuntime runtime)
        {
            alphaRuntime = runtime;
        }

        private void Awake()
        {
            worldRuntime ??= FindFirstObjectByType<H11WorldRuntime>();
            interactionController ??= FindFirstObjectByType<H11PlayerInteractionController>();
            alphaRuntime ??= FindFirstObjectByType<Alpha09WorldRuntime>();
        }

        public void ToggleOperations()
        {
            if (operationsPanel != null)
            {
                operationsPanel.SetActive(!operationsPanel.activeSelf);
                if (!operationsPanel.activeSelf && inventoryPanel != null)
                {
                    inventoryPanel.SetActive(false);
                }

                Refresh();
            }
        }

        public void TryBuyNearby()
        {
            var merchant = FindNearestMerchant();
            SetStatus(merchant != null && merchant.BuyFirstAvailable()
                ? "Compra realizada"
                : "Acércate a un comerciante");
            Refresh();
        }

        public void TrySellNearby()
        {
            var merchant = FindNearestMerchant();
            if (merchant == null || worldRuntime == null)
            {
                SetStatus("Acércate a un comerciante");
                return;
            }

            var item = worldRuntime.Inventory.GetAt(0);
            SetStatus(item.HasValue && merchant.Sell(item.Value.ItemId)
                ? "Venta realizada"
                : "No hay objetos para vender");
            Refresh();
        }

        public void TryEquipFirstAvailable()
        {
            if (worldRuntime == null)
            {
                SetStatus("Inventario no disponible");
                return;
            }

            for (var index = 0; index < worldRuntime.Inventory.Capacity; index++)
            {
                var item = worldRuntime.Inventory.GetAt(index);
                if (item.HasValue && item.Value.IsEquippable
                    && worldRuntime.TryEquip(item.Value.ItemId))
                {
                    SetStatus("Objeto equipado: " + item.Value.DisplayName);
                    Refresh();
                    return;
                }
            }

            SetStatus("No hay objetos equipables");
        }

        public void TryConsumeFirstAvailable()
        {
            if (worldRuntime == null)
            {
                SetStatus("Inventario no disponible");
                return;
            }

            for (var index = 0; index < worldRuntime.Inventory.Capacity; index++)
            {
                var item = worldRuntime.Inventory.GetAt(index);
                if (item.HasValue && (item.Value.Category == ItemCategory.Consumable
                    || item.Value.Category == ItemCategory.Food)
                    && worldRuntime.TryConsume(item.Value.ItemId))
                {
                    SetStatus("Consumido: " + item.Value.DisplayName);
                    Refresh();
                    return;
                }
            }

            SetStatus("No hay consumibles");
        }

        public void TryCraftFirstRecipe()
        {
            alphaRuntime ??= FindFirstObjectByType<Alpha09WorldRuntime>();
            if (alphaRuntime == null || alphaRuntime.Recipes.Count == 0)
            {
                SetStatus("Crafting no disponible");
                return;
            }

            foreach (var recipe in alphaRuntime.Recipes.Values)
            {
                if (alphaRuntime.TryCraft(recipe.Id))
                {
                    SetStatus("Fabricado: " + recipe.DisplayName);
                    Refresh();
                    return;
                }
            }

            SetStatus("Faltan materiales");
        }

        public void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message ?? string.Empty;
            }
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextRefresh)
            {
                return;
            }

            _nextRefresh = Time.unscaledTime + 0.25f;
            Refresh();
        }

        private void Refresh()
        {
            if (worldRuntime == null)
            {
                return;
            }

            worldRuntime.Initialize();
            if (worldRuntime.Wallet == null || worldRuntime.Inventory == null
                || worldRuntime.MissionLog == null)
            {
                return;
            }

            if (goldText != null)
            {
                goldText.text = $"Oro  {worldRuntime.Wallet.Balance}";
            }

            if (missionText != null)
            {
                var missions = new StringBuilder("MISIONES\n");
                foreach (var mission in worldRuntime.MissionLog.Snapshots)
                {
                    missions.Append(mission.State == MissionLogState.ReadyToTurnIn ? "✓ " : "• ")
                        .Append(mission.Title).Append(" [").Append(mission.Category).Append("]\n");
                    foreach (var objective in mission.Objectives)
                    {
                        missions.Append("  ")
                            .Append(objective.Current).Append("/").Append(objective.Required)
                            .Append(" ").Append(ReadableTarget(objective.TargetId)).Append("\n");
                    }
                }

                missionText.text = missions.ToString();
            }

            if (inventoryText != null)
            {
                var inventory = new StringBuilder("INVENTARIO\n");
                for (var index = 0; index < worldRuntime.Inventory.Capacity; index++)
                {
                    var item = worldRuntime.Inventory.GetAt(index);
                    if (!item.HasValue)
                    {
                        continue;
                    }

                    inventory.Append("• ").Append(item.Value.DisplayName)
                        .Append(" [").Append(item.Value.Rarity).Append("]");
                    if (item.Value.Quantity > 1)
                    {
                        inventory.Append(" x").Append(item.Value.Quantity);
                    }

                    inventory.Append("\n");
                    if (!string.IsNullOrWhiteSpace(item.Value.Description))
                    {
                        inventory.Append("  ").Append(item.Value.Description).Append("\n");
                    }
                }

                for (var slot = 0; slot <= (int)Lumbre.Game.Domain.Inventory.EquipmentSlot.Amulet; slot++)
                {
                    var equipped = worldRuntime.Loadout.Get((Lumbre.Game.Domain.Inventory.EquipmentSlot)slot);
                    if (equipped.HasValue)
                    {
                        inventory.Append("EQUIPADO: ").Append(equipped.Value.DisplayName).Append("\n");
                    }
                }

                inventoryText.text = inventory.ToString();
            }

            if (interactionController?.LastNpc != null && statusText != null
                && !string.IsNullOrWhiteSpace(interactionController.LastNpc.LastMessage))
            {
                statusText.text = interactionController.LastNpc.LastMessage;
            }
        }

        private H11MerchantController FindNearestMerchant()
        {
            if (interactionController == null)
            {
                return null;
            }

            var merchants = FindObjectsByType<H11MerchantController>(FindObjectsSortMode.None);
            H11MerchantController nearest = null;
            var distance = 2.5f;
            foreach (var merchant in merchants)
            {
                var candidate = Vector2.Distance(interactionController.transform.position,
                    merchant.transform.position);
                if (candidate <= distance)
                {
                    nearest = merchant;
                    distance = candidate;
                }
            }

            return nearest;
        }

        private static string ReadableTarget(string targetId)
        {
            if (string.IsNullOrWhiteSpace(targetId))
            {
                return "objetivo";
            }

            if (targetId.StartsWith("alpha-item-", System.StringComparison.Ordinal))
            {
                return "recurso de expedición";
            }

            if (targetId == "Forest" || targetId == "DeepForest" || targetId == "Swamp"
                || targetId == "Cemetery" || targetId == "Fortress" || targetId == "Port"
                || targetId == "Arena" || targetId == "Mines" || targetId == "CaveEntrance")
            {
                return Alpha09WorldRuntime.GetZoneDisplayName(targetId);
            }

            return targetId;
        }
    }
}
