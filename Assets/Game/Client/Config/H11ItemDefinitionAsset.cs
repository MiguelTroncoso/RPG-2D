using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Items;
using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    [CreateAssetMenu(menuName = "Lumbre/Item Definition", fileName = "Item_")]
    public sealed class H11ItemDefinitionAsset : ScriptableObject
    {
        public string itemId = "item";
        public string displayName = "Objeto";
        public ItemCategory category;
        public ItemRarity rarity;
        public int maxStack = 1;
        [Tooltip("-1 means not equippable")]
        public int equipmentSlot = -1;
        public int buyPrice = 5;
        public int sellPrice = 2;
        [TextArea] public string description;

        public ItemDefinitionModel ToModel()
        {
            EquipmentSlot? slot = equipmentSlot >= 0 && equipmentSlot <= (int)EquipmentSlot.Amulet
                ? (EquipmentSlot?)equipmentSlot
                : null;
            return new ItemDefinitionModel(itemId, displayName, category, rarity, maxStack,
                slot, buyPrice, sellPrice, description);
        }
    }
}
