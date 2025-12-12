using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OrderFlowController : MonoBehaviour
{
    public RecipeViewerUI recipeViewerUI;
    public DaySystem daySystem;
    public MixerShaker mixerShaker;
    public SpriteRenderer spriteRenderer;

    private CustomerSession currentCustomer;
    private Order currentOrder;
    public DialogueUI dialogueUI;

    public AudioSource audioSource;
    public AudioClip success;
    public AudioClip fail;
    public float volume = 0.5f;

    public CanvasGroup gameOverUI;         // UI for lose (fade in)
    public CanvasGroup gameWinUI;          // UI for win (fade in)
    public float endingFadeDuration = 1.0f;

    public AudioSource bgmSource;

    public AudioSource endingAudioSource;  // optional, separate from BGM
    public AudioClip gameOverClip;
    public AudioClip gameWinClip;
    public float endingMusicVolume = 0.8f;

    private bool gameStarted = false;
    private bool isEnding = false;

    private void Start()
    {
        mixerShaker.orderFlowController = this;
    }
    private void Update()
    {
        if (!isEnding) return;

        //when ending click or key to restart scene
        if (Input.GetMouseButtonDown(0) || Input.anyKeyDown)
        {
            RestartScene();
        }
    }

    public void BeginGame()
    {
        if (gameStarted) return;
        gameStarted = true;

        daySystem.StartDay();
        StartNextCustomer();
    }

    private void StartNextCustomer()
    {
        if (!daySystem.HasNextCustomer())
        {
            EndDay();
            return;
        }

        currentCustomer = daySystem.GetNextCustomer();
        currentOrder = currentCustomer.order;

        spriteRenderer.sprite = currentCustomer.data.portrait;

        mixerShaker.currentOrder = currentOrder;

        if (recipeViewerUI != null) recipeViewerUI.Hide();

        // Prepare order lines from DrinkMoodData
        string[] orderLinesToShow = null;

        DrinkMoodData moodData = daySystem.GetMoodData(currentOrder.mood);

        if (moodData != null && moodData.orderLines != null && moodData.orderLines.Length > 0)
        {
            orderLinesToShow = new[] { moodData.GetRandomOrderLine() };
        }
        else
        {
            orderLinesToShow = new[] { "..." };
            Debug.LogWarning($"No orderLines in DrinkMoodData for mood: {currentOrder.mood}");
        }

        List<string> allLines = new List<string>();

        if (currentCustomer.data.greetingLines != null && currentCustomer.data.greetingLines.Length > 0)
        {
            allLines.AddRange(currentCustomer.data.greetingLines);
        }

        allLines.AddRange(orderLinesToShow);

        if (allLines.Count == 0)
        {
            spriteRenderer.sprite = currentCustomer.data.wait;
            Debug.LogWarning("No dialogue lines for this customer. Showing recipe helper immediately.");
            ShowRecipeHelper();
            return;
        }

        dialogueUI.ShowLines(currentCustomer.Name, allLines, () =>
        {
            Debug.Log("Order callback invoked. Calling ShowRecipeHelper()");

            if (recipeViewerUI == null)
            {
                Debug.LogWarning("recipeViewerUI is null in callback.");
            }

            ShowRecipeHelper();
            Debug.Log("Customer finished greeting + order. Waiting for mix...");
        });
    }


    private void ShowRecipeHelper()
    {
        if (recipeViewerUI == null)
        {
            Debug.LogWarning("RecipeViewerUI is not assigned in OrderFlowController.");
            return;
        }

        var list = daySystem.allRecipes;

        // var list = new List<Recipe> { currentOrder.requestedRecipe };

        recipeViewerUI.ShowRecipes(list, 0);
    }

    public void OnDrinkServed(Order order, Drink drink)
    {
        if (drink == null)
        {
            Debug.Log("Serve failed: drink is null.");
            Debug.Log($"{currentCustomer.Name} (farewell): {currentCustomer.GetFarewell(false)}");
            StartNextCustomer();
            return;
        }

        if (drink.matchedRecipe == null)
        {
            Debug.Log("Served drink doesn't match any known recipe.");
            Debug.Log($"{currentCustomer.Name} (farewell): {currentCustomer.GetFarewell(false)}");
            StartNextCustomer();
            return;
        }

        Recipe mixed = drink.matchedRecipe;
        Recipe requested = order.requestedRecipe;



        bool moodMatch = (mixed.moods != null && mixed.moods.Contains(order.mood));
        bool exactRecipeMatch = (mixed == requested);

        Debug.Log($"Customer desired mood: {order.mood}");
        Debug.Log($"Served recipe: {mixed._name} (moods: {string.Join(", ", mixed.moods)})");

        bool correct = moodMatch;

        recipeViewerUI.Hide();

        string farewell = currentCustomer.GetFarewell(correct);

        if (correct)
        {
            spriteRenderer.sprite = currentCustomer.data.success;
            int baseReward = daySystem.baseRewardMoney;
            int ingredientCost = drink.GetTotalCost();
            int reward = baseReward + ingredientCost;
            daySystem.moneyManager.AddMoney(reward);

            audioSource.PlayOneShot(success, volume);
        }
        else
        {
            audioSource.PlayOneShot(fail, volume);

            spriteRenderer.sprite = currentCustomer.data.fail;
        }

        if (!string.IsNullOrEmpty(farewell))
        {
            dialogueUI.ShowLines(currentCustomer.Name, new[] { farewell }, () =>
            {
                StartNextCustomer();
            });
        }
        else
        {
            StartNextCustomer();
        }
    }

    private void EndDay()
    {
        daySystem.EndDay();
        bool quotaOk = daySystem.IsQuotaReached();

        if (quotaOk)
        {
            Debug.Log("Day finished, quota reached! (WIN)");
            StartCoroutine(ShowEndingScreen(true));
        }
        else
        {
            Debug.Log("Day finished, quota NOT reached! (GAME OVER)");
            StartCoroutine(ShowEndingScreen(false));
        }
    }

    private IEnumerator ShowEndingScreen(bool isWin)
    {
        if (mixerShaker != null) mixerShaker.enabled = false;

        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }

        CanvasGroup targetUI = isWin ? gameWinUI : gameOverUI;
        AudioClip targetClip = isWin ? gameWinClip : gameOverClip;

        if (targetUI != null)
        {
            targetUI.gameObject.SetActive(true);
            targetUI.alpha = 0f;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / Mathf.Max(endingFadeDuration, 0.01f);
                targetUI.alpha = Mathf.Lerp(0f, 1f, t);
                yield return null;
            }
            targetUI.alpha = 1f;
        }

        if (endingAudioSource != null && targetClip != null)
        {
            endingAudioSource.clip = targetClip;
            endingAudioSource.loop = true;
            endingAudioSource.volume = endingMusicVolume;
            endingAudioSource.Play();
        }

        isEnding = true;
    }

    private void RestartScene()
    {
        Time.timeScale = 1f;

        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
