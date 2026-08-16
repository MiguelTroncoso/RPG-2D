using System.Collections.Generic;
using Lumbre.Game.Domain.Crafting;
using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    [System.Serializable]
    public sealed class Alpha09CraftingIngredientAsset
    {
        public string itemId;
        public int quantity = 1;
    }

    [CreateAssetMenu(menuName = "Lumbre/Alpha 0.9/Crafting Recipe", fileName = "Recipe_")]
    public sealed class Alpha09CraftingRecipeAsset : ScriptableObject
    {
        public string recipeId = "recipe";
        public string displayName = "Receta";
        public string outputItemId;
        public int outputQuantity = 1;
        public Alpha09CraftingIngredientAsset[] ingredients;

        public CraftRecipeDefinition ToModel()
        {
            var models = new List<CraftingIngredient>();
            if (ingredients != null)
            {
                foreach (var ingredient in ingredients)
                {
                    if (ingredient != null)
                    {
                        models.Add(new CraftingIngredient(ingredient.itemId, ingredient.quantity));
                    }
                }
            }

            return new CraftRecipeDefinition(recipeId, displayName, outputItemId,
                outputQuantity, models);
        }
    }
}
