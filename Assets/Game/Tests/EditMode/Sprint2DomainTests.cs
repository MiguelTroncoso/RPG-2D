using System.Collections.Generic;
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
    }
}
