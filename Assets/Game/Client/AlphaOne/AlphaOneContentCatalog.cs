using Lumbre.Game.Client.Config;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    [CreateAssetMenu(menuName = "Lumbre/Alpha 1.0/Content Catalog", fileName = "AlphaOneContentCatalog")]
    public sealed class AlphaOneContentCatalog : ScriptableObject
    {
        public H11ItemDefinitionAsset[] items;
        public H11MissionDefinitionAsset[] mainMissions;
        public H11MissionDefinitionAsset[] sideMissions;
        public H11MissionDefinitionAsset[] repeatableMissions;
        public H11NpcDefinition[] npcs;
        public H11EnemyDefinitionAsset[] enemies;
        public H11LootTableAsset[] lootTables;
        public Alpha09CraftingRecipeAsset[] recipes;

        public H11ItemDefinitionAsset FindItem(string itemId)
        {
            if (items == null || string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            foreach (var item in items)
            {
                if (item != null && item.itemId == itemId)
                {
                    return item;
                }
            }

            return null;
        }
    }
}
