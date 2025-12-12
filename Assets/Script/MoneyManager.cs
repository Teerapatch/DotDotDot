using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public int balance;

    public bool CanAfford(int amount)
    {
        return balance >= amount;
    }

    public void AddMoney(int amount)
    {
        balance += amount;
    }

    public bool Spend(int amount)
    {
        if (!CanAfford(amount)) return false;
        balance -= amount;
        return true;
    }

    public int GetBalance()
    {
        return balance;
    }
}
