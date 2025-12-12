using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Scriptable Objects/Recipe")]
public class Recipe : ScriptableObject
{
    public string _name;

    public string description;

    //public DrinkMood mood;
    public List<DrinkMood> moods;

    public List<IngredientAmount> requiredIngredients;

    public bool requiresOnTheRocks;
    public Sprite resultSprite;
    public Sprite banner;

    public bool Matches(Drink drink)
    {
        if (requiresOnTheRocks != drink.onTheRocks)
            return false;

        if (drink.ingredientsUsed.Count != requiredIngredients.Count)
            return false;

        foreach (var req in requiredIngredients)
        {
            var match = drink.ingredientsUsed.Find(d => d.ingredient == req.ingredient && d.amount == req.amount);

            if (match == null) return false;
        }

        return true;
    }
}
