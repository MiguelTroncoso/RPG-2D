using System.Collections.Generic;
using System.Runtime.Serialization;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Missions;
using Lumbre.Game.Domain.World;

namespace Lumbre.Game.Domain.Persistence
{
    public static class SaveSchema
    {
        public const int CurrentVersion = 3;
    }

    [DataContract]
    public sealed class SaveGameData
    {
        public SaveGameData()
        {
            SchemaVersion = SaveSchema.CurrentVersion;
            Experience = new ExperiencePersistenceData();
            Mission = new MissionPersistenceData();
            Inventory = new InventoryPersistenceData();
            SafePosition = new SafePositionData();
            MissionLog = new MissionLogPersistenceData();
            Gold = new GoldPersistenceData();
            EquipmentLoadout = new EquipmentLoadoutPersistenceData();
            NpcProgress = new NpcProgressPersistenceData();
            AlphaWorld = new AlphaWorldPersistenceData();
        }

        [DataMember(Order = 1)]
        public int SchemaVersion { get; set; }

        [DataMember(Order = 2)]
        public ExperiencePersistenceData Experience { get; set; }

        [DataMember(Order = 3)]
        public MissionPersistenceData Mission { get; set; }

        [DataMember(Order = 4)]
        public InventoryPersistenceData Inventory { get; set; }

        [DataMember(Order = 5)]
        public string EquippedItemId { get; set; }

        [DataMember(Order = 6)]
        public SafePositionData SafePosition { get; set; }

        [DataMember(Order = 7)]
        public MissionLogPersistenceData MissionLog { get; set; }

        [DataMember(Order = 8)]
        public GoldPersistenceData Gold { get; set; }

        [DataMember(Order = 9)]
        public EquipmentLoadoutPersistenceData EquipmentLoadout { get; set; }

        [DataMember(Order = 10)]
        public NpcProgressPersistenceData NpcProgress { get; set; }

        [DataMember(Order = 11)]
        public InventoryPersistenceData RpgInventory { get; set; }

        [DataMember(Order = 12)]
        public AlphaWorldPersistenceData AlphaWorld { get; set; }

        public static SaveGameData CreateNew()
        {
            return new SaveGameData
            {
                SchemaVersion = SaveSchema.CurrentVersion,
                Experience = ExperiencePersistenceData.CreateNew(),
                Mission = MissionPersistenceData.CreateNew(),
                Inventory = InventoryPersistenceData.CreateNew(),
                EquippedItemId = string.Empty,
                SafePosition = new SafePositionData(),
                MissionLog = new MissionLogPersistenceData(),
                Gold = new GoldPersistenceData(),
                EquipmentLoadout = new EquipmentLoadoutPersistenceData(),
                NpcProgress = new NpcProgressPersistenceData(),
                RpgInventory = new InventoryPersistenceData { Capacity = 24 },
                AlphaWorld = new AlphaWorldPersistenceData()
            };
        }
    }

    [DataContract]
    public sealed class ExperiencePersistenceData
    {
        public ExperiencePersistenceData()
        {
            AppliedSourceIds = new List<string>();
        }

        [DataMember(Order = 1)]
        public int Level { get; set; }

        [DataMember(Order = 2)]
        public int TotalExperience { get; set; }

        [DataMember(Order = 3)]
        public int MaxLevel { get; set; }

        [DataMember(Order = 4)]
        public int ExperienceToNextLevel { get; set; }

        [DataMember(Order = 5)]
        public List<string> AppliedSourceIds { get; set; }

        public static ExperiencePersistenceData CreateNew()
        {
            return new ExperiencePersistenceData
            {
                Level = 1,
                TotalExperience = 0,
                MaxLevel = 2,
                ExperienceToNextLevel = 100
            };
        }
    }

    [DataContract]
    public sealed class MissionPersistenceData
    {
        public MissionPersistenceData()
        {
            ProcessedDefeatIds = new List<string>();
        }

        [DataMember(Order = 1)]
        public string MissionId { get; set; }

        [DataMember(Order = 2)]
        public MissionState State { get; set; }

        [DataMember(Order = 3)]
        public int MordeluzDefeated { get; set; }

        [DataMember(Order = 4)]
        public int ResonantDefeated { get; set; }

        [DataMember(Order = 5)]
        public bool RewardDelivered { get; set; }

        [DataMember(Order = 6)]
        public List<string> ProcessedDefeatIds { get; set; }

        public static MissionPersistenceData CreateNew()
        {
            return new MissionPersistenceData
            {
                MissionId = H5MissionModel.MissionId,
                State = MissionState.Available,
                MordeluzDefeated = 0,
                ResonantDefeated = 0,
                RewardDelivered = false
            };
        }
    }

    [DataContract]
    public sealed class InventoryPersistenceData
    {
        public InventoryPersistenceData()
        {
            Items = new List<InventoryItemPersistenceData>();
        }

        [DataMember(Order = 1)]
        public int Capacity { get; set; }

        [DataMember(Order = 2)]
        public List<InventoryItemPersistenceData> Items { get; set; }

        public static InventoryPersistenceData CreateNew()
        {
            return new InventoryPersistenceData
            {
                Capacity = 6
            };
        }
    }

    [DataContract]
    public sealed class InventoryItemPersistenceData
    {
        [DataMember(Order = 1)]
        public string ItemId { get; set; }

        [DataMember(Order = 2)]
        public string DisplayName { get; set; }

        [DataMember(Order = 3)]
        public EquipmentSlot? EquipmentSlot { get; set; }

        [DataMember(Order = 4)]
        public ItemCategory Category { get; set; }

        [DataMember(Order = 5)]
        public ItemRarity Rarity { get; set; }

        [DataMember(Order = 6)]
        public string Description { get; set; }

        [DataMember(Order = 7)]
        public int Quantity { get; set; }

        [DataMember(Order = 8)]
        public int MaxStack { get; set; }
    }

    [DataContract]
    public sealed class MissionLogPersistenceData
    {
        public MissionLogPersistenceData()
        {
            Entries = new List<MissionEntryPersistenceData>();
        }

        [DataMember(Order = 1)]
        public List<MissionEntryPersistenceData> Entries { get; set; }
    }

    [DataContract]
    public sealed class MissionEntryPersistenceData
    {
        public MissionEntryPersistenceData()
        {
            Progress = new List<int>();
        }

        [DataMember(Order = 1)]
        public string MissionId { get; set; }

        [DataMember(Order = 2)]
        public MissionLogState State { get; set; }

        [DataMember(Order = 3)]
        public List<int> Progress { get; set; }
    }

    [DataContract]
    public sealed class GoldPersistenceData
    {
        [DataMember(Order = 1)]
        public int Balance { get; set; }
    }

    [DataContract]
    public sealed class EquipmentLoadoutPersistenceData
    {
        public EquipmentLoadoutPersistenceData()
        {
            Items = new List<InventoryItemPersistenceData>();
        }

        [DataMember(Order = 1)]
        public List<InventoryItemPersistenceData> Items { get; set; }
    }

    [DataContract]
    public sealed class NpcProgressPersistenceData
    {
        public NpcProgressPersistenceData()
        {
            InteractedNpcIds = new List<string>();
        }

        [DataMember(Order = 1)]
        public List<string> InteractedNpcIds { get; set; }
    }

    [DataContract]
    public sealed class AlphaWorldPersistenceData
    {
        public AlphaWorldPersistenceData()
        {
            UnlockedMaps = new List<string>();
            CraftedRecipeIds = new List<string>();
        }

        [DataMember(Order = 1)]
        public string CurrentZoneId { get; set; }

        [DataMember(Order = 2)]
        public string CurrentClimate { get; set; }

        [DataMember(Order = 3)]
        public string CurrentCheckpointId { get; set; }

        [DataMember(Order = 4)]
        public float TimeOfDay { get; set; }

        [DataMember(Order = 5)]
        public List<string> UnlockedMaps { get; set; }

        [DataMember(Order = 6)]
        public List<string> CraftedRecipeIds { get; set; }
    }

    [DataContract]
    public sealed class SafePositionData
    {
        public SafePositionData()
        {
        }

        public SafePositionData(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        [DataMember(Order = 1)]
        public float X { get; set; }

        [DataMember(Order = 2)]
        public float Y { get; set; }

        [DataMember(Order = 3)]
        public float Z { get; set; }
    }
}
