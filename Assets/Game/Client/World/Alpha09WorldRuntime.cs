using System;
using System.Collections.Generic;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Domain.Crafting;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.Persistence;
using UnityEngine;

namespace Lumbre.Game.Client.World
{
    [DefaultExecutionOrder(-70)]
    public sealed class Alpha09WorldRuntime : MonoBehaviour
    {
        [System.NonSerialized] private H11WorldRuntime worldRuntime;
        [SerializeField] private Alpha09CraftingRecipeAsset[] recipeAssets;
        [SerializeField] private string startingZone = "Bastion";
        [SerializeField] private string startingClimate = "Brasa";
        [SerializeField, Min(30f)] private float dayLengthSeconds = 240f;

        private readonly Dictionary<string, CraftRecipeDefinition> _recipes =
            new Dictionary<string, CraftRecipeDefinition>(StringComparer.Ordinal);
        private readonly HashSet<string> _unlockedMaps =
            new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _craftedRecipeIds =
            new HashSet<string>(StringComparer.Ordinal);
        private CraftingModel _crafting;
        private float _elapsed;

        public event Action StateChanged;
        public H11WorldRuntime WorldRuntime => worldRuntime;
        public string CurrentZoneId { get; private set; }
        public string CurrentZoneDisplayName => GetZoneDisplayName(CurrentZoneId);
        public string CurrentClimate { get; private set; }
        public string CurrentCheckpointId { get; private set; }
        public bool IsNight => TimeOfDayNormalized >= 0.72f || TimeOfDayNormalized < 0.2f;
        public float TimeOfDayNormalized => dayLengthSeconds <= 0f
            ? 0f
            : Mathf.Repeat(_elapsed / dayLengthSeconds, 1f);
        public string TimeOfDayLabel => IsNight ? "Noche" : "Día";
        public IReadOnlyCollection<string> UnlockedMaps => _unlockedMaps;
        public IReadOnlyCollection<string> CraftedRecipeIds => _craftedRecipeIds;
        public IReadOnlyDictionary<string, CraftRecipeDefinition> Recipes => _recipes;

        public static string GetZoneDisplayName(string zoneId)
        {
            switch (zoneId ?? string.Empty)
            {
                case "Bastion": return "Bastión";
                case "Forest": return "Bosque Inicial";
                case "DeepForest": return "Bosque Profundo";
                case "Swamp": return "Pantano";
                case "Mines": return "Minas";
                case "CaveEntrance": return "Entrada de Cueva";
                case "Caves": return "Cuevas";
                case "Cemetery": return "Cementerio";
                case "Fortress": return "Fortaleza";
                case "MainCity": return "Ciudad Principal";
                case "Port": return "Puerto";
                case "Arena": return "Arena";
                case "Road": return "Camino";
                case "FirstContinent": return "Primer Continente";
                default: return string.IsNullOrWhiteSpace(zoneId) ? "Bastión" : zoneId;
            }
        }

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            if (!UnityEngine.Application.isPlaying || Time.timeScale <= 0f)
            {
                return;
            }

            _elapsed += Time.deltaTime;
        }

        private void OnDestroy()
        {
            if (worldRuntime?.EventBus != null)
            {
                worldRuntime.EventBus.Published -= HandleDomainEvent;
            }
        }

        public void Configure(H11WorldRuntime runtime, Alpha09CraftingRecipeAsset[] recipes)
        {
            if (_crafting != null)
            {
                return;
            }

            worldRuntime = runtime;
            recipeAssets = recipes;
        }

        public void Initialize()
        {
            if (_crafting != null)
            {
                return;
            }

            worldRuntime ??= FindFirstObjectByType<H11WorldRuntime>();
            worldRuntime?.Initialize();
            _crafting = new CraftingModel();
            CurrentZoneId = string.IsNullOrWhiteSpace(CurrentZoneId) ? startingZone : CurrentZoneId;
            CurrentClimate = string.IsNullOrWhiteSpace(CurrentClimate) ? startingClimate : CurrentClimate;
            CurrentCheckpointId = string.IsNullOrWhiteSpace(CurrentCheckpointId)
                ? CurrentZoneId + ":checkpoint"
                : CurrentCheckpointId;
            _unlockedMaps.Add(CurrentZoneId);
            _recipes.Clear();
            if (recipeAssets != null)
            {
                foreach (var asset in recipeAssets)
                {
                    if (asset != null && !string.IsNullOrWhiteSpace(asset.recipeId))
                    {
                        _recipes[asset.recipeId] = asset.ToModel();
                    }
                }
            }

            if (worldRuntime?.EventBus != null)
            {
                worldRuntime.EventBus.Published += HandleDomainEvent;
            }
        }

        public void EnterZone(string zoneId, string climate = null)
        {
            Initialize();
            if (string.IsNullOrWhiteSpace(zoneId))
            {
                return;
            }

            CurrentZoneId = zoneId;
            if (!string.IsNullOrWhiteSpace(climate))
            {
                CurrentClimate = climate;
            }

            _unlockedMaps.Add(zoneId);
            CurrentCheckpointId = zoneId + ":checkpoint";
            StateChanged?.Invoke();
        }

        public void RegisterCheckpoint(string checkpointId)
        {
            if (!string.IsNullOrWhiteSpace(checkpointId))
            {
                CurrentCheckpointId = checkpointId;
                StateChanged?.Invoke();
            }
        }

        public bool TryCraft(string recipeId)
        {
            Initialize();
            if (worldRuntime == null || !_recipes.TryGetValue(recipeId ?? string.Empty, out var recipe))
            {
                return false;
            }

            var result = _crafting.TryCraft(worldRuntime.Inventory, recipe, CreateItem);
            if (result.Succeeded)
            {
                _craftedRecipeIds.Add(recipe.Id);
                worldRuntime.Publish(new CraftCompletedEvent(recipe.Id, recipe.OutputItemId,
                    recipe.OutputQuantity));
                StateChanged?.Invoke();
            }

            return result.Succeeded;
        }

        public void Capture(SaveGameData data)
        {
            Initialize();
            if (data == null)
            {
                return;
            }

            data.AlphaWorld = new AlphaWorldPersistenceData
            {
                CurrentZoneId = CurrentZoneId,
                CurrentClimate = CurrentClimate,
                CurrentCheckpointId = CurrentCheckpointId,
                TimeOfDay = TimeOfDayNormalized,
                UnlockedMaps = new List<string>(_unlockedMaps),
                CraftedRecipeIds = new List<string>(_craftedRecipeIds)
            };
        }

        public void Restore(SaveGameData data)
        {
            Initialize();
            var saved = data?.AlphaWorld;
            if (saved == null)
            {
                return;
            }

            CurrentZoneId = string.IsNullOrWhiteSpace(saved.CurrentZoneId) ? startingZone : saved.CurrentZoneId;
            CurrentClimate = string.IsNullOrWhiteSpace(saved.CurrentClimate) ? startingClimate : saved.CurrentClimate;
            CurrentCheckpointId = string.IsNullOrWhiteSpace(saved.CurrentCheckpointId)
                ? CurrentZoneId + ":checkpoint"
                : saved.CurrentCheckpointId;
            _elapsed = Mathf.Clamp01(saved.TimeOfDay) * Mathf.Max(30f, dayLengthSeconds);
            _unlockedMaps.Clear();
            _craftedRecipeIds.Clear();
            if (saved.UnlockedMaps != null)
            {
                foreach (var map in saved.UnlockedMaps)
                {
                    if (!string.IsNullOrWhiteSpace(map))
                    {
                        _unlockedMaps.Add(map);
                    }
                }
            }

            _unlockedMaps.Add(CurrentZoneId);
            if (saved.CraftedRecipeIds != null)
            {
                foreach (var recipeId in saved.CraftedRecipeIds)
                {
                    if (!string.IsNullOrWhiteSpace(recipeId))
                    {
                        _craftedRecipeIds.Add(recipeId);
                    }
                }
            }
            StateChanged?.Invoke();
        }

        private InventoryItem CreateItem(string itemId, int quantity)
        {
            if (worldRuntime != null && worldRuntime.ItemDefinitions.TryGetValue(itemId, out var definition))
            {
                return definition.ToModel().CreateItem(quantity);
            }

            return default;
        }

        private void HandleDomainEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is ZoneVisitedEvent visited)
            {
                EnterZone(visited.ZoneId);
            }
        }
    }
}
