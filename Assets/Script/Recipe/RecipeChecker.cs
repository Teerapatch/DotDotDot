using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RecipeChecker : MonoBehaviour
{
    [Header("List of all Recipes")]
    public List<Recipe> allRecipes;

    public void Awake()
    {
        CheckRecipes();
    }

    // Run both checks
    public void CheckRecipes()
    {
        CheckForDuplicateRecipes();
        CountIngredientsUsage();
    }

    // --- Duplicate detection ------------------------------------------------
    private void CheckForDuplicateRecipes()
    {
        if (allRecipes == null || allRecipes.Count == 0)
        {
            Debug.Log("No recipes to check.");
            return;
        }

        // key -> list of recipes that share the same composition
        var groups = new Dictionary<string, List<Recipe>>();

        foreach (var recipe in allRecipes)
        {
            if (recipe == null) continue;

            string key = GetRecipeComparisonKey(recipe);

            if (!groups.ContainsKey(key))
                groups[key] = new List<Recipe>();

            groups[key].Add(recipe);
        }

        var duplicatesFound = false;
        foreach (var kvp in groups)
        {
            if (kvp.Value.Count > 1)
            {
                duplicatesFound = true;
                Debug.Log($"Duplicate recipe group (count={kvp.Value.Count}):");
                foreach (var r in kvp.Value)
                {
                    Debug.Log($" - {r._name} (requiresOnTheRocks={r.requiresOnTheRocks})");
                }
            }
        }

        if (!duplicatesFound)
        {
            Debug.Log("No duplicate recipes found.");
        }
    }

    // Create a stable key representing a recipe's composition.
    // Uses ingredient name (or instance id) + amount; sorts entries so order is ignored.
    private string GetRecipeComparisonKey(Recipe recipe)
    {
        if (recipe == null) return string.Empty;

        var parts = new List<string>();

        // include whether recipe requires on the rocks
        parts.Add($"rocks:{recipe.requiresOnTheRocks}");

        // include moods if considered part of identity
        if (recipe.moods != null && recipe.moods.Count > 0)
        {
            var moodKeys = recipe.moods.Select(m => m.ToString()).OrderBy(s => s);
            parts.Add("moods:" + string.Join(",", moodKeys));
        }
        else
        {
            parts.Add("moods:None");
        }

        // ingredient entries: ingredient id/name + amount
        if (recipe.requiredIngredients != null)
        {
            var ingredientEntries = new List<string>();
            foreach (var ia in recipe.requiredIngredients)
            {
                if (ia == null || ia.ingredient == null) continue;
                string ingId = GetIngredientId(ia.ingredient);
                ingredientEntries.Add($"{ingId}:{ia.amount}");
            }
            ingredientEntries.Sort();
            parts.Add("ings:" + string.Join(";", ingredientEntries));
        }
        else
        {
            parts.Add("ings:None");
        }

        return string.Join("|", parts);
    }

    // --- Ingredient usage counting -----------------------------------------
    private void CountIngredientsUsage()
    {
        if (allRecipes == null || allRecipes.Count == 0)
        {
            Debug.Log("No recipes to count ingredients from.");
            return;
        }

        var usage = new Dictionary<string, int>();
        var displayNames = new Dictionary<string, string>(); // id -> display name

        foreach (var recipe in allRecipes)
        {
            if (recipe == null || recipe.requiredIngredients == null) continue;

            foreach (var ia in recipe.requiredIngredients)
            {
                if (ia == null || ia.ingredient == null) continue;

                string ingId = GetIngredientId(ia.ingredient);
                string display = GetIngredientDisplayName(ia.ingredient);

                if (!usage.ContainsKey(ingId))
                {
                    usage[ingId] = 0;
                    displayNames[ingId] = display;
                }

                usage[ingId] += ia.amount;
            }
        }

        if (usage.Count == 0)
        {
            Debug.Log("No ingredient usage recorded (recipes have no ingredients).");
            return;
        }

        Debug.Log("Ingredient usage (unsorted):");
        foreach (var kv in usage)
        {
            Debug.Log($"Ingredient: {displayNames[kv.Key]} (id: {kv.Key}), Total Amount Used: {kv.Value}");
        }

        // sort descending by usage
        var sorted = usage.OrderByDescending(kv => kv.Value).ToList();

        Debug.Log("Ingredient usage (sorted most -> least):");
        foreach (var kv in sorted)
        {
            Debug.Log($"Ingredient: {displayNames[kv.Key]} (id: {kv.Key}), Total Amount Used: {kv.Value}");
        }
    }

    // Helper: produce a stable id for an Ingredient.
    // Prefer explicit _name field; otherwise fallback to instance id
    private string GetIngredientId(Ingredient ingredient)
    {
        if (ingredient == null) return "null";
        if (!string.IsNullOrEmpty(ingredient._name))
            return ingredient._name;
        // fallback to Unity object name + instance id
        return $"{ingredient.name}_{ingredient.GetInstanceID()}";
    }

    // Helper: friendly display name
    private string GetIngredientDisplayName(Ingredient ingredient)
    {
        if (ingredient == null) return "null";
        if (!string.IsNullOrEmpty(ingredient._name)) return ingredient._name;
        return ingredient.name ?? $"Ingredient_{ingredient.GetInstanceID()}";
    }
}
