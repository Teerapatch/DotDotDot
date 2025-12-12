using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Order
{
    public Recipe requestedRecipe;
    public int rewardMoney;

    public DrinkMood mood;

    public Order(Recipe recipe, int rewardMoney)
    {
        this.requestedRecipe = recipe;
        this.rewardMoney = rewardMoney;
    }
}
