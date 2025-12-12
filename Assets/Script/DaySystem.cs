using System.Collections.Generic;
using UnityEngine;

public class DaySystem : MonoBehaviour
{
    public int currentDay;
    public int targetMoney;
    public MoneyManager moneyManager;

    [Header("Customers available today")]
    public List<CustomerData> availableCustomers;

    [Header("All possible recipes for orders")]
    public List<Recipe> allRecipes;

    [Header("Mood data bank")]
    public List<DrinkMoodData> moodDataList;

    [Header("Reward money per drink")]
    public int baseRewardMoney = 100;

    private Queue<CustomerSession> customerQueue = new Queue<CustomerSession>();

    public void StartDay()
    {
        customerQueue.Clear();

        var shuffled = new List<CustomerData>(availableCustomers);
        Shuffle(shuffled);

        foreach (var customer in shuffled)
        {
            //mood จาก MoodData 
            DrinkMood moodForThisOrder = GetRandomMoodFromBank();

            //recipe ที่รองรับ mood นี้
            Recipe recipeForThisOrder = GetRandomRecipeForMood(moodForThisOrder);

            //ไม่มีสูตรไหนรองรับ mood ช้สุ่มสูตรปกติแทน
            if (recipeForThisOrder == null)
            {
                recipeForThisOrder = GetRandomRecipe();
            }

            //สร้าง Order โดยที่ order.mood = moodFromBank
            Order order = new Order(recipeForThisOrder, baseRewardMoney);
            order.mood = moodForThisOrder;

            //เอาลูกค้าเข้าคิว
            customerQueue.Enqueue(new CustomerSession(customer, order));
        }
    }

    public bool HasNextCustomer() => customerQueue.Count > 0;

    public CustomerSession GetNextCustomer()
    {
        if (customerQueue.Count == 0) return null;
        return customerQueue.Dequeue();
    }

    public void EndDay()
    {
    }

    public bool IsQuotaReached()
    {
        return moneyManager.balance >= targetMoney;
    }

    private Recipe GetRandomRecipe()
    {
        if (allRecipes == null || allRecipes.Count == 0) return null;
        int index = Random.Range(0, allRecipes.Count);
        return allRecipes[index];
    }

    public DrinkMoodData GetMoodData(DrinkMood mood)
    {
        return moodDataList.Find(m => m.mood == mood);
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = 0; i < list.Count; ++i)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    private DrinkMood GetRandomMoodFromBank()
    {
        if (moodDataList == null || moodDataList.Count == 0)
            return DrinkMood.Chill;  // default กันตาย

        int index = Random.Range(0, moodDataList.Count);
        return moodDataList[index].mood;
    }

    private Recipe GetRandomRecipeForMood(DrinkMood mood)
    {
        if (allRecipes == null || allRecipes.Count == 0) return null;

        List<Recipe> candidates = new List<Recipe>();

        foreach (var r in allRecipes)
        {
            if (r == null || r.moods == null) continue;
            if (r.moods.Contains(mood))
                candidates.Add(r);
        }

        if (candidates.Count == 0) return null;

        int index = Random.Range(0, candidates.Count);
        return candidates[index];
    }
}
