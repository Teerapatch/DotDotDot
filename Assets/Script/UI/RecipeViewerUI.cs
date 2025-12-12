using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[System.Serializable]
public class IngredientSlotUI
{
    public GameObject root;              // ???????? slot ??? (??????? hide ????????????)
    public Image iconImage;              // ???????????
    public TextMeshProUGUI amountText;   // ???????????????
}

public class RecipeViewerUI : MonoBehaviour
{
    [Header("Panel Root")]
    public GameObject panelRoot;             // panel ??????? recipe helper

    [Header("Recipe Header")]
    public TextMeshProUGUI recipeHeadText;   // ????????
    public TextMeshProUGUI recipeDescriptionText; // ????????????
    public Image recipeIconImage;            // icon ???????

    [Header("Ingredient Slots (max 4)")]
    public IngredientSlotUI[] ingredientSlots = new IngredientSlotUI[4];

    [Header("Navigation UI")]
    public TextMeshProUGUI pageText;         // "1 / 3" ???????

    private List<Recipe> recipes = new List<Recipe>();
    private int currentIndex = 0;

    public AudioSource audioSource;
    public AudioClip click;
    public float volume = 0.5f;

    // ?????????????????????? recipe ?? ?

    public void ShowRecipes(List<Recipe> recipesToShow, int startIndex = 0)
    {
        if (recipesToShow == null || recipesToShow.Count == 0)
        {
            Hide();
            return;
        }

        recipes = recipesToShow;
        currentIndex = Mathf.Clamp(startIndex, 0, recipes.Count - 1);

        if (panelRoot != null)
            panelRoot.SetActive(true);

        DisplayCurrentRecipe();
    }

    public void Hide()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void NextRecipe()
    {
        audioSource.PlayOneShot(click, volume);
        if (recipes == null || recipes.Count == 0) return;

        currentIndex = (currentIndex + 1) % recipes.Count;
        DisplayCurrentRecipe();
    }

    public void PreviousRecipe()
    {
        audioSource.PlayOneShot(click, volume);
        if (recipes == null || recipes.Count == 0) return;

        currentIndex = (currentIndex - 1 + recipes.Count) % recipes.Count;
        DisplayCurrentRecipe();
    }

    private void DisplayCurrentRecipe()
    {
        if (recipes == null || recipes.Count == 0) return;

        Recipe recipe = recipes[currentIndex];
        if (recipe == null) return;

        // ???? + description + icon
        if (recipeHeadText != null)
            recipeHeadText.text = recipe._name;                      // ??? _name ???????????

        if (recipeDescriptionText != null)
            recipeDescriptionText.text = recipe.description;         // ?????? field description ?? Recipe

        if (recipeIconImage != null)
            recipeIconImage.sprite = recipe.banner;

        // ???????? X / Y
        if (pageText != null)
            pageText.text = $"{currentIndex + 1} / {recipes.Count}";

        // ?????? ingredient 4 ????
        for (int i = 0; i < ingredientSlots.Length; i++)
        {
            var slot = ingredientSlots[i];
            if (slot == null) continue;

            if (slot.root != null)
                slot.root.SetActive(false);  // ??????????
        }

        if (recipe.requiredIngredients != null)
        {
            for (int i = 0; i < recipe.requiredIngredients.Count && i < ingredientSlots.Length; i++)
            {
                IngredientAmount ia = recipe.requiredIngredients[i];
                IngredientSlotUI slot = ingredientSlots[i];

                if (slot == null) continue;
                if (slot.root != null) slot.root.SetActive(true);

                if (slot.iconImage != null && ia.ingredient != null)
                    slot.iconImage.sprite = ia.ingredient.icon;      // ????? Ingredient ?? field icon

                if (slot.amountText != null)
                    slot.amountText.text = ia.amount.ToString();
            }
        }
    }
}
