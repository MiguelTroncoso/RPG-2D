using System;
using Lumbre.Game.Domain.Inventory;

namespace Lumbre.Game.Domain.Items
{
    public sealed class ItemDefinitionModel
    {
        public ItemDefinitionModel(string id, string displayName, ItemCategory category,
            ItemRarity rarity, int maxStack, EquipmentSlot? equipmentSlot, int buyPrice, int sellPrice,
            string description)
        {
            Id = id ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            Category = category;
            Rarity = rarity;
            MaxStack = Math.Max(1, maxStack);
            EquipmentSlot = equipmentSlot;
            BuyPrice = Math.Max(0, buyPrice);
            SellPrice = Math.Max(0, sellPrice);
            Description = description ?? string.Empty;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public ItemCategory Category { get; }
        public ItemRarity Rarity { get; }
        public int MaxStack { get; }
        public EquipmentSlot? EquipmentSlot { get; }
        public int BuyPrice { get; }
        public int SellPrice { get; }
        public string Description { get; }

        public InventoryItem CreateItem(int quantity = 1)
        {
            return new InventoryItem(Id, DisplayName, EquipmentSlot, Category, Rarity,
                Description, quantity, MaxStack);
        }
    }
}
