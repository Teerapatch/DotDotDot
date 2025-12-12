using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrinkMaker : MonoBehaviour
{
    public MoneyManager moneyManager;

    public Drink CreateDrink(List<IngredientAmount> chosen, bool onTheRocks)
    {
        Drink drink = new Drink();
        drink.ingredientsUsed = chosen;
        drink.onTheRocks = onTheRocks;

        return drink;
    }
}
