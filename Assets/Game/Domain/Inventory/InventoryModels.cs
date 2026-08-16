using System;
using System.Collections.Generic;
using Lumbre.Game.Domain.Persistence;

namespace Lumbre.Game.Domain.Inventory
{
    public enum EquipmentSlot
    {
        Relic = 0,
        Weapon = 1,
        Shield = 2,
        Helmet = 3,
        Armor = 4,
        Boots = 5,
        Pants = 6,
        Gloves = 7,
        Ring = 8,
        RingTwo = 9,
        Amulet = 10
    }

    public enum ItemCategory
    {
        Misc = 0,
        Weapon = 1,
        Armor = 2,
        Consumable = 3,
        Material = 4,
        Food = 5,
        Currency = 6
    }

    public enum ItemRarity
    {
        Common = 0,
        Uncommon = 1,
        Rare = 2,
        Epic = 3,
        Legendary = 4
    }

    public readonly struct InventoryItem : IEquatable<InventoryItem>
    {
        public InventoryItem(string itemId, string displayName, EquipmentSlot? equipmentSlot = null)
            : this(itemId, displayName, equipmentSlot, ItemCategory.Misc, ItemRarity.Common,
                string.Empty, 1, 1)
        {
        }

        public InventoryItem(string itemId, string displayName, EquipmentSlot? equipmentSlot,
            ItemCategory category, ItemRarity rarity, string description, int quantity,
            int maxStack)
        {
            ItemId = itemId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            EquipmentSlot = equipmentSlot;
            Category = category;
            Rarity = rarity;
            Description = description ?? string.Empty;
            Quantity = Math.Max(1, quantity);
            MaxStack = Math.Max(1, maxStack);
        }

        public string ItemId { get; }
        public string DisplayName { get; }
        public EquipmentSlot? EquipmentSlot { get; }
        public ItemCategory Category { get; }
        public ItemRarity Rarity { get; }
        public string Description { get; }
        public int Quantity { get; }
        public int MaxStack { get; }
        public bool IsValid => !string.IsNullOrWhiteSpace(ItemId);
        public bool IsEquippable => EquipmentSlot.HasValue;

        public InventoryItem WithQuantity(int quantity)
        {
            return new InventoryItem(ItemId, DisplayName, EquipmentSlot, Category, Rarity,
                Description, Math.Max(1, Math.Min(MaxStack, quantity)), MaxStack);
        }

        public bool Equals(InventoryItem other)
        {
            return string.Equals(ItemId, other.ItemId, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is InventoryItem other && Equals(other);
        }

        public override int GetHashCode()
        {
            return ItemId?.GetHashCode() ?? 0;
        }
    }

    public enum InventoryOperationCode
    {
        Added = 0,
        Duplicate = 1,
        Full = 2,
        InvalidItem = 3,
        Stacked = 4,
        InvalidQuantity = 5,
        MissingItem = 6
    }

    public readonly struct InventoryOperationResult
    {
        private InventoryOperationResult(InventoryOperationCode code, int slotIndex)
        {
            Code = code;
            SlotIndex = slotIndex;
        }

        public InventoryOperationCode Code { get; }
        public int SlotIndex { get; }
        public bool Succeeded => Code == InventoryOperationCode.Added
            || Code == InventoryOperationCode.Stacked;

        public static InventoryOperationResult Added(int slotIndex)
        {
            return new InventoryOperationResult(InventoryOperationCode.Added, slotIndex);
        }

        public static InventoryOperationResult Stacked(int slotIndex)
        {
            return new InventoryOperationResult(InventoryOperationCode.Stacked, slotIndex);
        }

        public static InventoryOperationResult Failure(InventoryOperationCode code)
        {
            return new InventoryOperationResult(code, -1);
        }
    }

    public sealed class InventoryModel
    {
        private readonly InventoryItem?[] _slots;

        public InventoryModel(int capacity)
        {
            Capacity = Math.Max(1, capacity);
            _slots = new InventoryItem?[Capacity];
        }

        public int Capacity { get; }
        public int Count { get; private set; }
        public int TotalQuantity
        {
            get
            {
                var total = 0;
                for (var index = 0; index < _slots.Length; index++)
                {
                    if (_slots[index].HasValue)
                    {
                        total += _slots[index].Value.Quantity;
                    }
                }

                return total;
            }
        }

        public InventoryItem? GetAt(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= Capacity)
            {
                return null;
            }

            return _slots[slotIndex];
        }

        public bool Contains(string itemId)
        {
            return FindSlot(itemId) >= 0;
        }

        public InventoryPersistenceData Capture()
        {
            var data = new InventoryPersistenceData
            {
                Capacity = Capacity
            };

            for (var index = 0; index < _slots.Length; index++)
            {
                if (!_slots[index].HasValue)
                {
                    continue;
                }

                var item = _slots[index].Value;
                data.Items.Add(new InventoryItemPersistenceData
                {
                    ItemId = item.ItemId,
                    DisplayName = item.DisplayName,
                    EquipmentSlot = item.EquipmentSlot,
                    Category = item.Category,
                    Rarity = item.Rarity,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    MaxStack = item.MaxStack
                });
            }

            return data;
        }

        public int Restore(InventoryPersistenceData data)
        {
            Clear();
            if (data?.Items == null)
            {
                return 0;
            }

            foreach (var savedItem in data.Items)
            {
                if (savedItem == null)
                {
                    continue;
                }

                TryAdd(new InventoryItem(
                    savedItem.ItemId,
                    savedItem.DisplayName,
                    savedItem.EquipmentSlot,
                    savedItem.Category,
                    savedItem.Rarity,
                    savedItem.Description,
                    savedItem.Quantity <= 0 ? 1 : savedItem.Quantity,
                    savedItem.MaxStack <= 0 ? 1 : savedItem.MaxStack));
            }

            return Count;
        }

        public void Clear()
        {
            Array.Clear(_slots, 0, _slots.Length);
            Count = 0;
        }

        public bool TryGet(string itemId, out InventoryItem item)
        {
            var slot = FindSlot(itemId);
            if (slot < 0)
            {
                item = default;
                return false;
            }

            item = _slots[slot].Value;
            return true;
        }

        public InventoryOperationResult TryAdd(InventoryItem item)
        {
            if (!item.IsValid)
            {
                return InventoryOperationResult.Failure(InventoryOperationCode.InvalidItem);
            }

            if (item.Quantity <= 0)
            {
                return InventoryOperationResult.Failure(InventoryOperationCode.InvalidQuantity);
            }

            var existingSlot = FindSlot(item.ItemId);
            if (existingSlot >= 0)
            {
                var existing = _slots[existingSlot].Value;
                if (existing.MaxStack <= 1 || item.MaxStack <= 1)
                {
                    return InventoryOperationResult.Failure(InventoryOperationCode.Duplicate);
                }

                var combined = Math.Min(existing.MaxStack, existing.Quantity + item.Quantity);
                if (combined == existing.Quantity)
                {
                    return InventoryOperationResult.Failure(InventoryOperationCode.Full);
                }

                _slots[existingSlot] = existing.WithQuantity(combined);
                return InventoryOperationResult.Stacked(existingSlot);
            }

            for (var index = 0; index < _slots.Length; index++)
            {
                if (_slots[index].HasValue)
                {
                    continue;
                }

                _slots[index] = item;
                Count++;
                return InventoryOperationResult.Added(index);
            }

            return InventoryOperationResult.Failure(InventoryOperationCode.Full);
        }

        public InventoryOperationResult TryRemove(string itemId, int quantity = 1)
        {
            if (quantity <= 0)
            {
                return InventoryOperationResult.Failure(InventoryOperationCode.InvalidQuantity);
            }

            var slot = FindSlot(itemId);
            if (slot < 0)
            {
                return InventoryOperationResult.Failure(InventoryOperationCode.MissingItem);
            }

            var item = _slots[slot].Value;
            if (quantity > item.Quantity)
            {
                return InventoryOperationResult.Failure(InventoryOperationCode.MissingItem);
            }

            if (quantity == item.Quantity)
            {
                _slots[slot] = null;
                Count--;
            }
            else
            {
                _slots[slot] = item.WithQuantity(item.Quantity - quantity);
            }

            return InventoryOperationResult.Added(slot);
        }

        private int FindSlot(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return -1;
            }

            for (var index = 0; index < _slots.Length; index++)
            {
                if (_slots[index].HasValue
                    && string.Equals(_slots[index].Value.ItemId, itemId, StringComparison.Ordinal))
                {
                    return index;
                }
            }

            return -1;
        }
    }

    public enum EquipmentOperationCode
    {
        Equipped = 0,
        MissingItem = 1,
        NotEquippable = 2,
        WrongSlot = 3,
        AlreadyEquipped = 4
    }

    public readonly struct EquipmentOperationResult
    {
        private EquipmentOperationResult(EquipmentOperationCode code)
        {
            Code = code;
        }

        public EquipmentOperationCode Code { get; }
        public bool Succeeded => Code == EquipmentOperationCode.Equipped;

        public static EquipmentOperationResult Success()
        {
            return new EquipmentOperationResult(EquipmentOperationCode.Equipped);
        }

        public static EquipmentOperationResult Failure(EquipmentOperationCode code)
        {
            return new EquipmentOperationResult(code);
        }
    }

    public sealed class EquipmentModel
    {
        private readonly EquipmentSlot _slot;
        private InventoryItem? _equippedItem;

        public EquipmentModel(EquipmentSlot slot)
        {
            _slot = slot;
        }

        public EquipmentSlot Slot => _slot;
        public InventoryItem? EquippedItem => _equippedItem;

        public string EquippedItemId => _equippedItem.HasValue
            ? _equippedItem.Value.ItemId
            : string.Empty;

        public EquipmentOperationResult TryEquip(InventoryModel inventory, string itemId)
        {
            if (inventory == null || !inventory.TryGet(itemId, out var item))
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.MissingItem);
            }

            if (!item.IsEquippable)
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.NotEquippable);
            }

            if (item.EquipmentSlot.Value != _slot)
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.WrongSlot);
            }

            if (_equippedItem.HasValue && _equippedItem.Value.Equals(item))
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.AlreadyEquipped);
            }

            _equippedItem = item;
            return EquipmentOperationResult.Success();
        }

        public EquipmentOperationResult Restore(InventoryModel inventory, string itemId)
        {
            _equippedItem = null;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return EquipmentOperationResult.Success();
            }

            return TryEquip(inventory, itemId);
        }

        public void Clear()
        {
            _equippedItem = null;
        }
    }

    public sealed class EquipmentLoadoutModel
    {
        private const int SlotCount = 11;
        private readonly InventoryItem?[] _slots = new InventoryItem?[SlotCount];

        public InventoryItem? Get(EquipmentSlot slot)
        {
            var index = (int)slot;
            return index >= 0 && index < _slots.Length ? _slots[index] : null;
        }

        public EquipmentOperationResult TryEquip(InventoryModel inventory, string itemId)
        {
            if (inventory == null || !inventory.TryGet(itemId, out var item))
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.MissingItem);
            }

            if (!item.IsEquippable)
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.NotEquippable);
            }

            var slot = (int)item.EquipmentSlot.Value;
            if (slot < 0 || slot >= _slots.Length)
            {
                return EquipmentOperationResult.Failure(EquipmentOperationCode.WrongSlot);
            }

            _slots[slot] = item;
            return EquipmentOperationResult.Success();
        }

        public IReadOnlyList<InventoryItemPersistenceData> Capture()
        {
            var result = new List<InventoryItemPersistenceData>();
            for (var index = 0; index < _slots.Length; index++)
            {
                if (!_slots[index].HasValue)
                {
                    continue;
                }

                var item = _slots[index].Value;
                result.Add(new InventoryItemPersistenceData
                {
                    ItemId = item.ItemId,
                    DisplayName = item.DisplayName,
                    EquipmentSlot = item.EquipmentSlot,
                    Category = item.Category,
                    Rarity = item.Rarity,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    MaxStack = item.MaxStack
                });
            }

            return result;
        }

        public void Restore(InventoryModel inventory, IEnumerable<InventoryItemPersistenceData> data)
        {
            Clear();
            if (inventory == null || data == null)
            {
                return;
            }

            foreach (var item in data)
            {
                if (item != null && !string.IsNullOrWhiteSpace(item.ItemId))
                {
                    TryEquip(inventory, item.ItemId);
                }
            }
        }

        public void Clear()
        {
            Array.Clear(_slots, 0, _slots.Length);
        }
    }
}
