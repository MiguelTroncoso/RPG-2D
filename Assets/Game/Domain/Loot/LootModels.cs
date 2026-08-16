using System;
using System.Collections.Generic;
using Lumbre.Game.Domain.Inventory;

namespace Lumbre.Game.Domain.Loot
{
    public sealed class LootEntryDefinition
    {
        public LootEntryDefinition(string itemId, int quantity, float probability)
        {
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
            Probability = Math.Max(0f, Math.Min(1f, probability));
        }

        public string ItemId { get; }
        public int Quantity { get; }
        public float Probability { get; }
    }

    public sealed class LootTableModel
    {
        private readonly IReadOnlyList<LootEntryDefinition> _entries;

        public LootTableModel(IEnumerable<LootEntryDefinition> entries)
        {
            _entries = new List<LootEntryDefinition>(entries ?? Array.Empty<LootEntryDefinition>());
        }

        public IReadOnlyList<LootEntryDefinition> Entries => _entries;

        public IReadOnlyList<InventoryItem> Roll(float normalizedRoll)
        {
            var result = new List<InventoryItem>();
            var roll = Math.Max(0f, Math.Min(0.999999f, normalizedRoll));
            foreach (var entry in _entries)
            {
                if (roll >= entry.Probability || string.IsNullOrWhiteSpace(entry.ItemId))
                {
                    continue;
                }

                result.Add(new InventoryItem(entry.ItemId, entry.ItemId, null,
                    ItemCategory.Misc, ItemRarity.Common, string.Empty, entry.Quantity, 1));
            }

            return result;
        }
    }
}
