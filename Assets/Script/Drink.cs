using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drink
{
    public List<IngredientAmount> ingredientsUsed;
    public bool onTheRocks;

    public Recipe matchedRecipe;

    public int GetTotalCost()
    {
        int total = 0;

        foreach (var ing in ingredientsUsed)
        {
            total += ing.amount * ing.ingredient.costPerUnit;
        }
        return total;
    }
}
