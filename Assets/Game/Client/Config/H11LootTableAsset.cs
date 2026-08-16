using System.Collections.Generic;
using Lumbre.Game.Domain.Loot;
using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    [System.Serializable]
    public sealed class H11LootEntryAsset
    {
        public string itemId;
        public int quantity = 1;
        [Range(0f, 1f)] public float probability = 0.25f;
    }

    [CreateAssetMenu(menuName = "Lumbre/Loot Table", fileName = "Loot_")]
    public sealed class H11LootTableAsset : ScriptableObject
    {
        public H11LootEntryAsset[] entries;

        public LootTableModel ToModel()
        {
            var models = new List<LootEntryDefinition>();
            if (entries != null)
            {
                foreach (var entry in entries)
                {
                    if (entry != null)
                    {
                        models.Add(new LootEntryDefinition(entry.itemId, entry.quantity, entry.probability));
                    }
                }
            }

            return new LootTableModel(models);
        }
    }
}
