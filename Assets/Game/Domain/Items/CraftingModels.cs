using System;
using System.Collections.Generic;
using Lumbre.Game.Domain.Inventory;

namespace Lumbre.Game.Domain.Crafting
{
    public sealed class CraftingIngredient
    {
        public CraftingIngredient(string itemId, int quantity)
        {
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
        }

        public string ItemId { get; }
        public int Quantity { get; }
    }

    public sealed class CraftRecipeDefinition
    {
        public CraftRecipeDefinition(string id, string displayName, string outputItemId,
            int outputQuantity, IEnumerable<CraftingIngredient> ingredients)
        {
            Id = id ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            OutputItemId = outputItemId ?? string.Empty;
            OutputQuantity = Math.Max(1, outputQuantity);
            Ingredients = new List<CraftingIngredient>(ingredients ?? Array.Empty<CraftingIngredient>());
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string OutputItemId { get; }
        public int OutputQuantity { get; }
        public IReadOnlyList<CraftingIngredient> Ingredients { get; }
    }

    public enum CraftingOperationCode
    {
        Crafted = 0,
        MissingIngredient = 1,
        InvalidRecipe = 2,
        InventoryFull = 3
    }

    public readonly struct CraftingOperationResult
    {
        private CraftingOperationResult(CraftingOperationCode code)
        {
            Code = code;
        }

        public CraftingOperationCode Code { get; }
        public bool Succeeded => Code == CraftingOperationCode.Crafted;

        public static CraftingOperationResult Success()
        {
            return new CraftingOperationResult(CraftingOperationCode.Crafted);
        }

        public static CraftingOperationResult Failure(CraftingOperationCode code)
        {
            return new CraftingOperationResult(code);
        }
    }

    public sealed class CraftingModel
    {
        public CraftingOperationResult TryCraft(InventoryModel inventory, CraftRecipeDefinition recipe,
            Func<string, int, InventoryItem> itemFactory)
        {
            if (inventory == null || recipe == null || itemFactory == null
                || string.IsNullOrWhiteSpace(recipe.OutputItemId)
                || recipe.Ingredients.Count == 0)
            {
                return CraftingOperationResult.Failure(CraftingOperationCode.InvalidRecipe);
            }

            foreach (var ingredient in recipe.Ingredients)
            {
                if (ingredient == null || !inventory.TryGet(ingredient.ItemId, out var item)
                    || item.Quantity < ingredient.Quantity)
                {
                    return CraftingOperationResult.Failure(CraftingOperationCode.MissingIngredient);
                }
            }

            foreach (var ingredient in recipe.Ingredients)
            {
                inventory.TryRemove(ingredient.ItemId, ingredient.Quantity);
            }

            var output = itemFactory(recipe.OutputItemId, recipe.OutputQuantity);
            if (!inventory.TryAdd(output).Succeeded)
            {
                foreach (var ingredient in recipe.Ingredients)
                {
                    inventory.TryAdd(itemFactory(ingredient.ItemId, ingredient.Quantity));
                }

                return CraftingOperationResult.Failure(CraftingOperationCode.InventoryFull);
            }

            return CraftingOperationResult.Success();
        }
    }
}
