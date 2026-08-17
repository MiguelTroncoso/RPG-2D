using System.Linq;
using Lumbre.Game.Client.World;
using UnityEngine;
using UnityEngine.UI;

namespace Lumbre.Game.Client.UI
{
    public sealed class Alpha09Hud : MonoBehaviour
    {
        [System.NonSerialized] private Alpha09WorldRuntime runtime;
        [SerializeField] private Text worldText;
        [SerializeField] private Text craftText;
        [SerializeField] private Button craftButton;
        [SerializeField] private string recipeId;
        private float _nextRefresh;

        public void Configure(Alpha09WorldRuntime worldRuntime, Text worldStatus,
            Text craftingStatus, Button button, string firstRecipeId)
        {
            runtime = worldRuntime;
            worldText = worldStatus;
            craftText = craftingStatus;
            craftButton = button;
            recipeId = firstRecipeId;
            if (craftButton != null)
            {
                craftButton.onClick.RemoveAllListeners();
                craftButton.onClick.AddListener(TryCraftFirstRecipe);
            }
        }

        public void TryCraftFirstRecipe()
        {
            if (runtime == null)
            {
                SetCraftStatus("Fabricación no disponible");
                return;
            }

            var succeeded = runtime.TryCraft(recipeId);
            SetCraftStatus(succeeded ? "Fabricado: " + recipeId : "Faltan materiales");
        }

        private void Awake()
        {
            runtime ??= FindFirstObjectByType<Alpha09WorldRuntime>();
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextRefresh)
            {
                return;
            }

            _nextRefresh = Time.unscaledTime + 0.25f;
            Refresh();
        }

        private void Refresh()
        {
            if (runtime == null)
            {
                return;
            }

            runtime.Initialize();
            if (worldText != null)
            {
                var checkpoint = string.IsNullOrWhiteSpace(runtime.CurrentCheckpointId)
                    ? "ninguno"
                    : runtime.CurrentCheckpointId;
                worldText.text = "ZONA  " + runtime.CurrentZoneDisplayName
                    + "   " + runtime.TimeOfDayLabel
                    + "\nCLIMA  " + runtime.CurrentClimate
                    + "   CHECKPOINT  " + checkpoint
                    + "\nMAPAS  " + runtime.UnlockedMaps.Count
                    + "   RECETAS HECHAS  " + runtime.CraftedRecipeIds.Count;
            }

            if (craftText != null && runtime.Recipes.Count > 0)
            {
                var recipe = runtime.Recipes.Values.FirstOrDefault();
                if (recipe != null)
                {
                    craftText.text = "FABRICAR  " + recipe.DisplayName;
                }
            }
        }

        private void SetCraftStatus(string message)
        {
            if (craftText != null)
            {
                craftText.text = message ?? string.Empty;
            }
        }
    }
}
