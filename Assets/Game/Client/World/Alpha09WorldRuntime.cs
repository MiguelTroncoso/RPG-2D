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
        [SerializeField] private H11WorldRuntime worldRuntime;
        [SerializeField] private Alpha09CraftingRecipeAsset[] recipeAssets;
        [SerializeField] private string startingZone = "Bastion";
        [SerializeField] private string startingClimate = "Brasa";
        [SerializeField, Min(30f)] private float dayLengthSeconds = 240f;

        private readonly Dictionary<string, CraftRecipeDefinition> _recipes =
            new Dictionary<string, CraftRecipeDefinition>(StringComparer.Ordinal);
        private readonly HashSet<string> _unlockedMaps =
            new HashSet<string>(StringComparer.Ordinal);
        private CraftingModel _crafting;
        private float _elapsed;

        public event Action StateChanged;
        public H11WorldRuntime WorldRuntime => worldRuntime;
        public string CurrentZoneId { get; private set; }
        public string CurrentClimate { get; private set; }
        public string CurrentCheckpointId { get; private set; }
        public bool IsNight => TimeOfDayNormalized >= 0.72f || TimeOfDayNormalized < 0.2f;
        public float TimeOfDayNormalized => dayLengthSeconds <= 0f
            ? 0f
            : Mathf.Repeat(_elapsed / dayLengthSeconds, 1f);
        public string TimeOfDayLabel => IsNight ? "Noche" : "Día";
        public IReadOnlyCollection<string> UnlockedMaps => _unlockedMaps;
        public IReadOnlyDictionary<string, CraftRecipeDefinition> Recipes => _recipes;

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
                UnlockedMaps = new List<string>(_unlockedMaps)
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
