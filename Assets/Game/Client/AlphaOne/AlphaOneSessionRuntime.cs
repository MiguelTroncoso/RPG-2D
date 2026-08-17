using System;
using System.Collections.Generic;
using System.IO;
using Lumbre.Game.Client.Config;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    [Serializable]
    public sealed class AlphaOneSaveData
    {
        public int schema = 1;
        public string playerName = "Viajero";
        public string classId = "guardian";
        public string currentScene = "World_Bastion";
        public string checkpointId = "Bastion:checkpoint";
        public int level = 1;
        public int experience;
        public int gold = 25;
        public List<string> inventory = new List<string>();
        public List<string> equipped = new List<string>();
        public List<string> completedMissions = new List<string>();
        public List<string> unlockedScenes = new List<string> { "World_Bastion" };
    }

    public sealed class AlphaOneSessionRuntime : MonoBehaviour
    {
        private const string SaveFileName = "lumbre-alpha1-save.json";
        public static AlphaOneSessionRuntime Active { get; private set; }

        [NonSerialized] private AlphaOneSaveData data;
        [NonSerialized] private string savePath;

        public AlphaOneSaveData Data => data ??= CreateDefault();
        public string PlayerName => Data.playerName;
        public string ClassId => Data.classId;
        public string CurrentScene => Data.currentScene;
        public int Level => Mathf.Max(1, Data.level);
        public int Experience => Mathf.Max(0, Data.experience);
        public int ExperienceToNextLevel => 100 + Mathf.Max(0, Level - 1) * 120;
        public int Gold => Mathf.Max(0, Data.gold);
        public IReadOnlyList<string> Inventory => Data.inventory;
        public IReadOnlyList<string> Equipped => Data.equipped;
        public int InventoryCapacity => 24;
        public bool HasSave => File.Exists(SavePath);
        private string SavePath => savePath ??= Path.Combine(UnityEngine.Application.persistentDataPath, SaveFileName);

        public static AlphaOneSessionRuntime Ensure()
        {
            if (Active != null)
            {
                return Active;
            }

            var existing = FindFirstObjectByType<AlphaOneSessionRuntime>();
            if (existing != null)
            {
                Active = existing;
                existing.Load();
                return existing;
            }

            var root = new GameObject("AlphaOneSession");
            return root.AddComponent<AlphaOneSessionRuntime>();
        }

        private void Awake()
        {
            if (Active != null && Active != this)
            {
                Destroy(gameObject);
                return;
            }

            Active = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public void NewGame(string playerName, string classId, string starterItemId)
        {
            data = CreateDefault();
            data.playerName = string.IsNullOrWhiteSpace(playerName) ? "Viajero" : playerName.Trim();
            data.classId = string.IsNullOrWhiteSpace(classId) ? "guardian" : classId;
            if (!string.IsNullOrWhiteSpace(starterItemId))
            {
                data.inventory.Add(starterItemId);
            }

            Save();
        }

        public void ContinueGame()
        {
            Load();
        }

        public void SetScene(string sceneName, string spawnId = null)
        {
            if (!string.IsNullOrWhiteSpace(sceneName))
            {
                Data.currentScene = sceneName;
                if (!Data.unlockedScenes.Contains(sceneName))
                {
                    Data.unlockedScenes.Add(sceneName);
                }
            }

            if (!string.IsNullOrWhiteSpace(spawnId))
            {
                Data.checkpointId = spawnId;
            }
        }

        public bool TryAddItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            if (Data.inventory.Count + quantity > InventoryCapacity)
            {
                return false;
            }

            for (var index = 0; index < quantity; index++)
            {
                Data.inventory.Add(itemId);
            }

            return true;
        }

        public bool TryRemoveItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            var removed = 0;
            for (var index = Data.inventory.Count - 1; index >= 0 && removed < quantity; index--)
            {
                if (!string.Equals(Data.inventory[index], itemId, StringComparison.Ordinal))
                {
                    continue;
                }

                Data.inventory.RemoveAt(index);
                removed++;
            }

            return removed == quantity;
        }

        public bool TrySpendGold(int amount)
        {
            if (amount < 0 || Gold < amount)
            {
                return false;
            }

            Data.gold -= amount;
            return true;
        }

        public void AddGold(int amount)
        {
            Data.gold = Mathf.Max(0, Gold + amount);
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Data.experience += amount;
            while (Data.experience >= ExperienceToNextLevel)
            {
                Data.experience -= ExperienceToNextLevel;
                Data.level = Mathf.Max(1, Data.level + 1);
            }
        }

        public void Equip(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !Data.inventory.Contains(itemId))
            {
                return;
            }

            if (!Data.equipped.Contains(itemId))
            {
                Data.equipped.Add(itemId);
            }
        }

        public bool TryCraft(Alpha09CraftingRecipeAsset recipe)
        {
            if (recipe == null || recipe.ingredients == null || string.IsNullOrWhiteSpace(recipe.outputItemId))
            {
                return false;
            }

            var ingredientCount = 0;
            foreach (var ingredient in recipe.ingredients)
            {
                if (ingredient == null || ingredient.quantity <= 0 || string.IsNullOrWhiteSpace(ingredient.itemId))
                {
                    return false;
                }

                ingredientCount += ingredient.quantity;
                if (CountItem(ingredient.itemId) < ingredient.quantity)
                {
                    return false;
                }
            }

            var outputQuantity = Mathf.Max(1, recipe.outputQuantity);
            if (Data.inventory.Count - ingredientCount + outputQuantity > InventoryCapacity)
            {
                return false;
            }

            foreach (var ingredient in recipe.ingredients)
            {
                if (!TryRemoveItem(ingredient.itemId, ingredient.quantity))
                {
                    return false;
                }
            }

            return TryAddItem(recipe.outputItemId, outputQuantity);
        }

        private int CountItem(string itemId)
        {
            var count = 0;
            foreach (var inventoryItem in Data.inventory)
            {
                if (string.Equals(inventoryItem, itemId, StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        public void CompleteMission(string missionId)
        {
            if (!string.IsNullOrWhiteSpace(missionId) && !Data.completedMissions.Contains(missionId))
            {
                Data.completedMissions.Add(missionId);
            }
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[AlphaOne] Save failed: {exception.Message}");
            }
        }

        public void Load()
        {
            data = CreateDefault();
            try
            {
                if (File.Exists(SavePath))
                {
                    var json = File.ReadAllText(SavePath);
                    var loaded = JsonUtility.FromJson<AlphaOneSaveData>(json);
                    if (loaded != null && loaded.schema == 1)
                    {
                        data = loaded;
                        data.inventory ??= new List<string>();
                        data.equipped ??= new List<string>();
                        data.completedMissions ??= new List<string>();
                        data.unlockedScenes ??= new List<string>();
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[AlphaOne] Save ignored: {exception.Message}");
            }
        }

        private static AlphaOneSaveData CreateDefault()
        {
            return new AlphaOneSaveData
            {
                playerName = "Viajero",
                classId = "guardian",
                currentScene = "World_Bastion",
                checkpointId = "Bastion:checkpoint",
                level = 1,
                gold = 25,
                inventory = new List<string>(),
                equipped = new List<string>(),
                completedMissions = new List<string>(),
                unlockedScenes = new List<string> { "World_Bastion" }
            };
        }
    }
}
