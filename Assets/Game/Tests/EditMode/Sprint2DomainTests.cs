using System.Collections.Generic;
using Lumbre.Game.Domain.Crafting;
using Lumbre.Game.Domain.Economy;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Loot;
using Lumbre.Game.Domain.Persistence;
using Lumbre.Game.Domain.Progression;
using Lumbre.Game.Domain.World;
using NUnit.Framework;

namespace Lumbre.Game.Tests.EditMode
{
    public sealed class Sprint2DomainTests
    {
        [Test]
        public void MissionLogSupportsMultipleActiveMissionsAndEventProgress()
        {
            var bus = new DomainEventBus();
            var definitions = new[]
            {
                new MissionDefinition("talk", "Talk", "", new[]
                {
                    new MissionObjectiveDefinition(MissionObjectiveType.TalkToNpc, "npc-a")
                }, 10, 5),
                new MissionDefinition("hunt", "Hunt", "", new[]
                {
                    new MissionObjectiveDefinition(MissionObjectiveType.DefeatEnemy, "Lobo", 2)
                }, 20, 10)
            };
            using (var log = new MissionLogModel(bus, definitions))
            {
                Assert.IsTrue(log.TryAccept("talk").Succeeded);
                Assert.IsTrue(log.TryAccept("hunt").Succeeded);
                bus.Publish(new NpcInteractionEvent("npc-a", "talk-1"));
                bus.Publish(new CombatantDefeatedEvent(CombatantKind.Lobo, "lobo-1"));
                bus.Publish(new CombatantDefeatedEvent(CombatantKind.Lobo, "lobo-2"));

                Assert.AreEqual(MissionLogState.ReadyToTurnIn, log.GetState("talk"));
                Assert.AreEqual(MissionLogState.ReadyToTurnIn, log.GetState("hunt"));
                Assert.IsTrue(log.TryTurnIn("talk").Succeeded);
                Assert.IsFalse(log.TryTurnIn("talk").Succeeded);
            }
        }

        [Test]
        public void MissionLogEnforcesPrerequisitesAndAllowsRepeatableMissions()
        {
            var bus = new DomainEventBus();
            var definitions = new[]
            {
                new MissionDefinition("main-01", "Primer rastro", "", new[]
                {
                    new MissionObjectiveDefinition(MissionObjectiveType.TalkToNpc, "nara")
                }, 10, 5, category: "Main"),
                new MissionDefinition("main-02", "Camino abierto", "", new[]
                {
                    new MissionObjectiveDefinition(MissionObjectiveType.VisitZone, "Bosque")
                }, 10, 5, category: "Main", prerequisiteMissionId: "main-01"),
                new MissionDefinition("daily-01", "Guardia del camino", "", new[]
                {
                    new MissionObjectiveDefinition(MissionObjectiveType.DefeatEnemy, "Lobo")
                }, 10, 5, category: "Repeatable", repeatable: true)
            };

            using (var log = new MissionLogModel(bus, definitions))
            {
                Assert.IsFalse(log.TryAccept("main-02").Succeeded);
                Assert.IsTrue(log.TryAccept("main-01").Succeeded);
                bus.Publish(new NpcInteractionEvent("nara", "intro"));
                Assert.AreEqual(MissionLogState.ReadyToTurnIn, log.GetState("main-01"));
                Assert.IsTrue(log.TryTurnIn("main-01").Succeeded);
                Assert.IsTrue(log.TryAccept("main-02").Succeeded);

                Assert.IsTrue(log.TryAccept("daily-01").Succeeded);
                bus.Publish(new CombatantDefeatedEvent(CombatantKind.Lobo, "lobo-repeatable"));
                Assert.IsTrue(log.TryTurnIn("daily-01").Succeeded);
                Assert.IsTrue(log.TryAccept("daily-01").Succeeded);
            }
        }

        [Test]
        public void InventoryStacksAndSupportsSixEquipmentSlots()
        {
            var inventory = new InventoryModel(4);
            var crystals = new InventoryItem("crystal", "Cristal azul", null,
                ItemCategory.Material, ItemRarity.Uncommon, "", 3, 20);
            Assert.IsTrue(inventory.TryAdd(crystals).Succeeded);
            Assert.IsTrue(inventory.TryAdd(crystals.WithQuantity(4)).Succeeded);
            Assert.AreEqual(7, inventory.GetAt(0).Value.Quantity);
            Assert.AreEqual(1, inventory.Count);

            var sword = new InventoryItem("sword", "Espada", EquipmentSlot.Weapon,
                ItemCategory.Weapon, ItemRarity.Common, "", 1, 1);
            var shield = new InventoryItem("shield", "Escudo", EquipmentSlot.Shield,
                ItemCategory.Armor, ItemRarity.Common, "", 1, 1);
            Assert.IsTrue(inventory.TryAdd(sword).Succeeded);
            Assert.IsTrue(inventory.TryAdd(shield).Succeeded);
            var loadout = new EquipmentLoadoutModel();
            Assert.IsTrue(loadout.TryEquip(inventory, "sword").Succeeded);
            Assert.IsTrue(loadout.TryEquip(inventory, "shield").Succeeded);
            Assert.AreEqual("sword", loadout.Get(EquipmentSlot.Weapon).Value.ItemId);
        }

        [Test]
        public void GoldWalletPreventsOverspending()
        {
            var wallet = new GoldWalletModel();
            Assert.IsTrue(wallet.TryAdd(50, "quest").Succeeded);
            Assert.IsTrue(wallet.TrySpend(20, "shop").Succeeded);
            Assert.IsFalse(wallet.TrySpend(31, "shop").Succeeded);
            Assert.AreEqual(30, wallet.Balance);
        }

        [Test]
        public void LootRollUsesConfiguredProbability()
        {
            var table = new LootTableModel(new[]
            {
                new LootEntryDefinition("wolf-meat", 2, 1f),
                new LootEntryDefinition("rare-sword", 1, 0f)
            });
            var loot = table.Roll(0.5f);
            Assert.AreEqual(1, loot.Count);
            Assert.AreEqual("wolf-meat", loot[0].ItemId);
            Assert.AreEqual(2, loot[0].Quantity);
        }

        [Test]
        public void SaveSchemaCreatesSeparateRpgInventoryAndGoldState()
        {
            var data = SaveGameData.CreateNew();
            Assert.AreEqual(SaveSchema.CurrentVersion, data.SchemaVersion);
            Assert.IsNotNull(data.RpgInventory);
            Assert.AreEqual(24, data.RpgInventory.Capacity);
            Assert.IsNotNull(data.Gold);
            Assert.IsNotNull(data.MissionLog);
        }

        [Test]
        public void Sprint2MissionRewardFeedsExistingExperienceProgression()
        {
            var bus = new DomainEventBus();
            using (var progression = new H6ProgressionModel(bus, new ExperienceModel(2, 100)))
            {
                bus.Publish(new Lumbre.Game.Domain.World.MissionRewardGrantedEvent(
                    "mission-frontier", 35, 30, "nara-fragment"));

                Assert.AreEqual(35, progression.Snapshot.TotalExperience);
                Assert.AreEqual(1, progression.Snapshot.Level);
            }
        }

        [Test]
        public void Alpha09CraftingConsumesIngredientsAndCreatesOutput()
        {
            var inventory = new InventoryModel(4);
            inventory.TryAdd(new InventoryItem("ore", "Mineral", null,
                ItemCategory.Material, ItemRarity.Common, "", 3, 10));
            var recipe = new CraftRecipeDefinition("forge", "Forja", "sword", 1,
                new[] { new CraftingIngredient("ore", 2) });
            var model = new CraftingModel();

            var result = model.TryCraft(inventory, recipe,
                (id, quantity) => new InventoryItem(id, "Espada", EquipmentSlot.Weapon,
                    ItemCategory.Weapon, ItemRarity.Common, "", quantity, 1));

            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(1, inventory.GetAt(0).Value.Quantity);
            Assert.AreEqual("sword", inventory.GetAt(1).Value.ItemId);
        }

        [Test]
        public void Alpha09MissionLogSupportsBossEscortAndDeliveryEvents()
        {
            var bus = new DomainEventBus();
            var definition = new MissionDefinition("alpha", "Alpha", "", new[]
            {
                new MissionObjectiveDefinition(MissionObjectiveType.DefeatBoss, "Boss"),
                new MissionObjectiveDefinition(MissionObjectiveType.EscortNpc, "npc-alpha-01"),
                new MissionObjectiveDefinition(MissionObjectiveType.DeliverItem, "alpha-item-001")
            }, 10, 5);
            using (var log = new MissionLogModel(bus, new[] { definition }))
            {
                Assert.IsTrue(log.TryAccept("alpha").Succeeded);
                bus.Publish(new CombatantDefeatedEvent(CombatantKind.Boss, "boss", 25));
                bus.Publish(new EscortCompletedEvent("npc-alpha-01", "escort"));
                bus.Publish(new ItemDeliveredEvent("alpha-item-001", 1, "delivery"));
                Assert.AreEqual(MissionLogState.ReadyToTurnIn, log.GetState("alpha"));
            }
        }

        [Test]
        public void Alpha09SaveContainsWorldProgressAndExtendedEquipmentSlots()
        {
            var data = SaveGameData.CreateNew();
            data.AlphaWorld.CurrentZoneId = "DeepForest";
            data.AlphaWorld.UnlockedMaps.Add("DeepForest");
            var gloves = new InventoryItem("gloves", "Guantes", EquipmentSlot.Gloves,
                ItemCategory.Armor, ItemRarity.Rare, "", 1, 1);
            Assert.IsTrue(new InventoryModel(2).TryAdd(gloves).Succeeded);
            Assert.AreEqual("DeepForest", data.AlphaWorld.CurrentZoneId);
            Assert.Contains("DeepForest", data.AlphaWorld.UnlockedMaps);
            Assert.AreEqual(SaveSchema.CurrentVersion, data.SchemaVersion);
            Assert.AreEqual(EquipmentSlot.Gloves, gloves.EquipmentSlot.Value);
        }
    }
}
