using System.Collections.Generic;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.Missions;
using Lumbre.Game.Domain.Economy;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Persistence;
using Lumbre.Game.Domain.World;
using UnityEngine;

namespace Lumbre.Game.Client.World
{
    [DefaultExecutionOrder(-80)]
    public sealed class H11WorldRuntime : MonoBehaviour
    {
        [System.NonSerialized] private H5MissionRuntime legacyMissionRuntime;
        [SerializeField] private H11MissionDefinitionAsset[] missionDefinitions;
        [SerializeField] private H11ItemDefinitionAsset[] itemDefinitions;
        [SerializeField] private int inventoryCapacity = 24;
        [SerializeField] private int startingGold = 25;
        [SerializeField] private string[] startingItemIds;

        private readonly Dictionary<string, H11ItemDefinitionAsset> _items =
            new Dictionary<string, H11ItemDefinitionAsset>();
        private DomainEventBus _eventBus;
        private MissionLogModel _missionLog;
        private InventoryModel _inventory;
        private EquipmentLoadoutModel _loadout;
        private GoldWalletModel _wallet;

        public DomainEventBus EventBus => _eventBus;
        public MissionLogModel MissionLog => _missionLog;
        public InventoryModel Inventory => _inventory;
        public EquipmentLoadoutModel Loadout => _loadout;
        public GoldWalletModel Wallet => _wallet;
        public IReadOnlyDictionary<string, H11ItemDefinitionAsset> ItemDefinitions => _items;

        private void Awake()
        {
            Initialize();
        }

        private void OnDestroy()
        {
            _missionLog?.Dispose();
            if (_eventBus != null)
            {
                _eventBus.Published -= HandleDomainEvent;
            }
        }

        public void Configure(H5MissionRuntime runtime, H11MissionDefinitionAsset[] missions,
            H11ItemDefinitionAsset[] items)
        {
            if (_missionLog != null)
            {
                return;
            }

            legacyMissionRuntime = runtime;
            missionDefinitions = missions;
            itemDefinitions = items;
        }

        public void ConfigureInventory(int capacity, int gold)
        {
            if (_missionLog != null)
            {
                return;
            }

            inventoryCapacity = Mathf.Max(1, capacity);
            startingGold = Mathf.Max(0, gold);
        }

        public void ConfigureStartingItems(params string[] itemIds)
        {
            if (_missionLog != null)
            {
                return;
            }

            startingItemIds = itemIds ?? new string[0];
        }

        public void Initialize()
        {
            if (_missionLog != null)
            {
                return;
            }

            legacyMissionRuntime ??= FindFirstObjectByType<H5MissionRuntime>();
            _eventBus = legacyMissionRuntime != null
                ? legacyMissionRuntime.EventBus
                : new DomainEventBus();
            var definitions = new List<MissionDefinition>();
            if (missionDefinitions != null)
            {
                foreach (var definition in missionDefinitions)
                {
                    if (definition != null)
                    {
                        definitions.Add(definition.ToModel());
                    }
                }
            }

            _missionLog = new MissionLogModel(_eventBus, definitions, 8);
            _inventory = new InventoryModel(Mathf.Max(1, inventoryCapacity));
            _loadout = new EquipmentLoadoutModel();
            _wallet = new GoldWalletModel();
            _wallet.TryAdd(Mathf.Max(0, startingGold), "new-game");
            _items.Clear();
            if (itemDefinitions != null)
            {
                foreach (var item in itemDefinitions)
                {
                    if (item != null && !string.IsNullOrWhiteSpace(item.itemId))
                    {
                        _items[item.itemId] = item;
                    }
                }
            }

            if (startingItemIds != null)
            {
                foreach (var itemId in startingItemIds)
                {
                    if (_items.TryGetValue(itemId ?? string.Empty, out var startingItem))
                    {
                        _inventory.TryAdd(startingItem.ToModel().CreateItem(1));
                    }
                }
            }

            _eventBus.Published += HandleDomainEvent;
        }

        public void Publish(IDomainEvent domainEvent)
        {
            Initialize();
            _eventBus.Publish(domainEvent);
        }

        public bool TryAcceptMission(string missionId)
        {
            Initialize();
            return _missionLog.TryAccept(missionId).Succeeded;
        }

        public bool TryTurnInMission(string missionId)
        {
            Initialize();
            return _missionLog.TryTurnIn(missionId).Succeeded;
        }

        public bool TryCollectItem(string itemId, int quantity, string collectionId)
        {
            Initialize();
            if (!_items.TryGetValue(itemId ?? string.Empty, out var definition))
            {
                return false;
            }

            var result = _inventory.TryAdd(definition.ToModel().CreateItem(quantity));
            if (!result.Succeeded)
            {
                return false;
            }

            _eventBus.Publish(new ItemCollectedEvent(itemId, quantity, collectionId));
            return true;
        }

        public bool TryEquip(string itemId)
        {
            Initialize();
            return _loadout.TryEquip(_inventory, itemId).Succeeded;
        }

        public bool TryConsume(string itemId, int quantity = 1)
        {
            Initialize();
            if (!_items.TryGetValue(itemId ?? string.Empty, out var definition)
                || (definition.category != ItemCategory.Consumable
                    && definition.category != ItemCategory.Food))
            {
                return false;
            }

            if (!_inventory.TryRemove(itemId, quantity).Succeeded)
            {
                return false;
            }

            _eventBus.Publish(new ItemConsumedEvent(itemId, quantity));
            return true;
        }

        public bool TryBuy(string itemId, int quantity = 1)
        {
            Initialize();
            if (!_items.TryGetValue(itemId ?? string.Empty, out var definition))
            {
                return false;
            }

            var item = definition.ToModel().CreateItem(quantity);
            var cost = definition.buyPrice * Mathf.Max(1, quantity);
            if (!_wallet.TrySpend(cost, "shop:buy:" + itemId).Succeeded)
            {
                return false;
            }

            if (!_inventory.TryAdd(item).Succeeded)
            {
                _wallet.TryAdd(cost, "shop:refund:" + itemId);
                return false;
            }

            PublishGoldChanged(cost, true, "shop:buy:" + itemId);
            return true;
        }

        public bool TrySell(string itemId, int quantity = 1)
        {
            Initialize();
            if (!_items.TryGetValue(itemId ?? string.Empty, out var definition)
                || !_inventory.Contains(itemId))
            {
                return false;
            }

            if (!_inventory.TryRemove(itemId, quantity).Succeeded)
            {
                return false;
            }

            var value = definition.sellPrice * Mathf.Max(1, quantity);
            _wallet.TryAdd(value, "shop:sell:" + itemId);
            PublishGoldChanged(value, false, "shop:sell:" + itemId);
            return true;
        }

        public void ApplyLoot(H11LootTableAsset lootTable, string sourceId, float roll)
        {
            Initialize();
            if (lootTable == null)
            {
                return;
            }

            foreach (var item in lootTable.ToModel().Roll(roll))
            {
                if (item.ItemId == "gold")
                {
                    _wallet.TryAdd(item.Quantity, sourceId);
                    PublishGoldChanged(item.Quantity, false, sourceId);
                }
                else
                {
                    TryCollectItem(item.ItemId, item.Quantity, sourceId);
                }
            }
        }

        public void Restore(SaveGameData data)
        {
            Initialize();
            if (data == null)
            {
                return;
            }

            _missionLog.Restore(data.MissionLog);
            if (data.RpgInventory != null)
            {
                _inventory.Restore(data.RpgInventory);
            }
            _loadout.Restore(_inventory, data.EquipmentLoadout?.Items);
            _wallet.Restore(data.Gold);
        }

        public void Capture(SaveGameData data)
        {
            Initialize();
            if (data == null)
            {
                return;
            }

            data.MissionLog = _missionLog.Capture();
            data.RpgInventory = _inventory.Capture();
            data.EquipmentLoadout = new EquipmentLoadoutPersistenceData
            {
                Items = new List<InventoryItemPersistenceData>(_loadout.Capture())
            };
            data.Gold = _wallet.Capture();
        }

        private void HandleDomainEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is MissionRewardGrantedEvent reward)
            {
                if (reward.Gold > 0)
                {
                    _wallet.TryAdd(reward.Gold, "mission:" + reward.MissionId);
                    PublishGoldChanged(reward.Gold, false, "mission:" + reward.MissionId);
                }

                if (!string.IsNullOrWhiteSpace(reward.ItemId))
                {
                    TryCollectItem(reward.ItemId, 1, "mission:" + reward.MissionId);
                }
            }
        }

        private void PublishGoldChanged(int amount, bool spent, string sourceId)
        {
            _eventBus.Publish(new GoldChangedEvent(amount, _wallet.Balance, sourceId, spent));
        }
    }
}
