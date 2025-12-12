using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class MixerIngredientUI
{
    public Ingredient ingredient;
    public GameObject root;
    public TextMeshProUGUI amountText;
}

public class MixerController : MonoBehaviour, IOntherock
{
    public MoneyManager moneyManager;

    public List<IngredientAmount> currentIngredients = new List<IngredientAmount>();
    public bool isOnTheRocks = false;

    private Collider2D col;

    public List<MixerIngredientUI> ingredientUISlots = new List<MixerIngredientUI>();
    private Dictionary<Ingredient, MixerIngredientUI> uiLookup = new Dictionary<Ingredient, MixerIngredientUI>();
    public GameObject onTheRocksIndicator;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip addIngredientClip;
    public float addIngredientVolume = 0.5f;


    private void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col == null)
        {
            Debug.LogWarning("MixerController: Please add a Collider2D to the Mixer object.");
        }

        uiLookup.Clear();
        foreach (var slot in ingredientUISlots)
        {
            if (slot == null || slot.ingredient == null) continue;

            uiLookup[slot.ingredient] = slot;

            if (slot.root != null)
                slot.root.SetActive(false);
        }
    }

    public bool IsPointInside(Vector2 worldPoint)
    {
        if (col == null) return false;
        return col.OverlapPoint(worldPoint);
    }

    public bool HasIngredients()
    {
        return currentIngredients != null && currentIngredients.Count > 0;
    }

    public void AddIngredient(Ingredient ingredient, int amount)
    {
        if (ingredient == null || amount <= 0) return;

        int cost = ingredient.costPerUnit * amount;

        if (moneyManager != null)
        {
            if (!moneyManager.CanAfford(cost))
            {
                Debug.Log($"Not enough money to add {ingredient.name} x{amount}");
                return; // ไม่พอเงิน -> ไม่ได้เทของ
            }

            moneyManager.Spend(cost);
        }

        var existing = currentIngredients.Find(i => i.ingredient == ingredient);
        if (existing != null)
        {
            existing.amount += amount;
        }
        else
        {
            var ia = new IngredientAmount
            {
                ingredient = ingredient,
                amount = amount
            };
            currentIngredients.Add(ia);
        }

        Debug.Log($"Mixer: Added {amount} of {ingredient.name}, cost {cost}");

        UpdateIngredientUI(ingredient);

        PlayAddIngredientSound();
    }

    public void ClearMixer()
    {
        currentIngredients.Clear();
        isOnTheRocks = false;

        foreach (var slot in ingredientUISlots)
        {
            if (slot == null) continue;

            if (slot.root != null)
                slot.root.SetActive(false);

            if (slot.amountText != null)
                slot.amountText.text = "";
        }

        UpdateOnTheRocksUI();
    }

    public List<IngredientAmount> GetCurrentIngredientsCopy()
    {
        var copy = new List<IngredientAmount>();
        foreach (var ia in currentIngredients)
        {
            copy.Add(new IngredientAmount
            {
                ingredient = ia.ingredient,
                amount = ia.amount
            });
        }
        return copy;
    }

    public void ToggleOnTheRocks()
    {
        isOnTheRocks = !isOnTheRocks;
        Debug.Log("OnTheRocks = " + isOnTheRocks);

        PlayAddIngredientSound();
        UpdateOnTheRocksUI();
    }
    private void UpdateOnTheRocksUI()
    {
        if (onTheRocksIndicator != null)
            onTheRocksIndicator.SetActive(isOnTheRocks);
    }

    private void UpdateIngredientUI(Ingredient ingredient)
    {
        if (ingredient == null) return;

        // หา data ปัจจุบันของ ingredient นี้
        var data = currentIngredients.Find(i => i.ingredient == ingredient);
        int amount = data != null ? data.amount : 0;

        if (!uiLookup.TryGetValue(ingredient, out var slot))
        {
            // ไม่มีช่อง UI ที่ map กับ ingredient นี้
            return;
        }

        if (slot.root != null)
            slot.root.SetActive(amount > 0);

        if (slot.amountText != null)
            slot.amountText.text = amount > 0 ? amount.ToString() : "";
    }

    private void PlayAddIngredientSound()
    {
        if (audioSource != null && addIngredientClip != null)
        {
            audioSource.PlayOneShot(addIngredientClip, addIngredientVolume);
        }
    }
}

public interface IOntherock
{
    void ToggleOnTheRocks();
}
