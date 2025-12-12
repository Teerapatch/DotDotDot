using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class MixerShaker : MonoBehaviour
{
    public MixerController mixer;
    public DrinkMaker drinkMaker;
    public Order currentOrder;
    public OrderFlowController orderFlowController;

    public ServeZone serveZone;
    public SpriteRenderer mixerSpriteRenderer;
    public Sprite defaultMixerSprite;

    [Header("Shaking Settings")]
    public float requiredShakeDistance = 100f;
    public float mixDuration = 0.5f;
    public int shakeCount = 0;
    public int shakeAmountMix = 20;

    [Header("BTD Icon (Sprite Swap)")]
    public Image btdImage;
    public Sprite btdNormalSprite;
    public Sprite btdShakeSpriteA;
    public Sprite btdShakeSpriteB;
    public float btdFrameDuration = 0.08f;

    private bool btdIsShaking = false;
    private float btdFrameTimer = 0f;
    private bool btdUseFrameA = true;


    [Header("Shake Audio Settings")]
    public AudioSource shakeAudioSource;
    public AudioClip shakeSound;
    public float shakeVolume = 0.5f;
    public float shakePitchMin = 0.8f;
    public float shakePitchMax = 1.2f;
    public int shakeIntervalThreshold = 10;

    [Header("After Mix Settings")]
    public Transform mixedRestPoint;
    public Vector3 mixedScale = new Vector3(1.2f, 1.2f, 1f);

    public float ShakeProgress => Mathf.Clamp01(shakeAccumulated / Mathf.Max(0.0001f, requiredShakeDistance));

    private bool isDragging = false;
    private bool isMixing = false;

    private Vector3 startPosition;
    private Vector3 lastPosition;
    public float shakeAccumulated = 0f;
    private float zOffset;

    private Vector3 originalScale;

    private bool hasFinishedDrink = false;
    private Drink pendingDrink;
    private Order pendingOrder;

    [Header("All possible recipes")]
    public List<Recipe> allRecipes;

    private void Start()
    {
        startPosition = transform.position;
        zOffset = transform.position.z;
        originalScale = transform.localScale;

        if (mixerSpriteRenderer == null)
            mixerSpriteRenderer = GetComponent<SpriteRenderer>();

        if (shakeAudioSource == null)
            shakeAudioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (btdIsShaking && btdImage != null &&
            btdShakeSpriteA != null && btdShakeSpriteB != null)
        {
            btdFrameTimer += Time.deltaTime;

            if (btdFrameTimer >= btdFrameDuration)
            {
                btdFrameTimer = 0f;
                btdUseFrameA = !btdUseFrameA;

                btdImage.sprite = btdUseFrameA ? btdShakeSpriteA : btdShakeSpriteB;
            }
        }
    }

    private void OnMouseDown()
    {
        if (isMixing) return;

        //Can't shake if no ingredients
        if (!hasFinishedDrink && !mixer.HasIngredients())
        {
            Debug.Log("Cannot shake: no ingredients in mixer.");
            return;
        }

        if (!hasFinishedDrink)
            SetBTDShaking(true);

        isDragging = true;
        lastPosition = transform.position;

        //Reset shake gauge
        if (!hasFinishedDrink)
        {
            shakeAccumulated = 0f;
        }
    }

    private void OnMouseDrag()
    {

        mixerSpriteRenderer.sortingOrder = 5;
        if (!isDragging || isMixing) return;

        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z + zOffset;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = zOffset;
        transform.position = worldPos;

        if (hasFinishedDrink)
            return;

        Vector3 delta = transform.position - lastPosition;
        shakeAccumulated += delta.magnitude;
        lastPosition = transform.position;

        if (shakeAccumulated >= shakeIntervalThreshold && shakeAudioSource != null && shakeSound != null)
        {
            PlayShakeSound();
            Debug.Log("SOUND!!");
            shakeAccumulated = 0f;
            shakeCount = shakeCount + 1;
        }

        if (!isMixing && shakeCount >= shakeAmountMix)
        {
            StartCoroutine(MixCoroutine());
        }
    }

    private void OnMouseUp()
    {
        if (!hasFinishedDrink)
            SetBTDShaking(false);

        isDragging = false;
        mixerSpriteRenderer.sortingOrder = 1;

        if (!isMixing && !hasFinishedDrink)
        {
            ReturnToStartPosition();
            return;
        }

        if (hasFinishedDrink)
        {
            bool served = false;

            if (serveZone != null && serveZone.IsPointInside(transform.position))
            {
                served = true;
            }

            if (served)
            {
                if (orderFlowController != null)
                {
                    orderFlowController.OnDrinkServed(pendingOrder, pendingDrink);
                }

                ResetAfterServe();
            }
            else
            {
                if (mixedRestPoint != null)
                    transform.position = mixedRestPoint.position;
                else
                    ReturnToStartPosition();
            }
        }
    }

    private IEnumerator MixCoroutine()
    {
        isMixing = true;
        isDragging = false;
        SetBTDShaking(false);

        yield return new WaitForSeconds(mixDuration);

        List<IngredientAmount> chosen = mixer.GetCurrentIngredientsCopy();
        Drink finalDrink = drinkMaker.CreateDrink(chosen, mixer.isOnTheRocks);

        mixer.ClearMixer();

        isMixing = false;
        shakeAccumulated = 0f;
        shakeCount = 0;

        if (finalDrink == null)
        {
            Debug.Log("Mix failed.");
            hasFinishedDrink = false;
            pendingDrink = null;
            pendingOrder = null;
            SetDefaultSprite();
            ReturnToStartPosition();
            yield break;
        }

        Recipe matched = FindMatchingRecipe(finalDrink);

        if (matched == null)
        {
            Debug.Log("Mix result does NOT match ANY recipe.");
            hasFinishedDrink = false;
            pendingDrink = null;
            pendingOrder = null;
            SetDefaultSprite();
            ReturnToStartPosition();
            yield break;
        }

        finalDrink.matchedRecipe = matched;

        hasFinishedDrink = true;
        pendingDrink = finalDrink;
        pendingOrder = currentOrder;

        if (mixedRestPoint != null)
            transform.position = mixedRestPoint.position;
        else
            ReturnToStartPosition();

        transform.localScale = mixedScale;

        if (mixerSpriteRenderer != null && matched.resultSprite != null)
        {
            mixerSpriteRenderer.sprite = matched.resultSprite;
        }

        Debug.Log($"Mixed drink as recipe: {matched.name}");
    }

    private void ResetAfterServe()
    {
        hasFinishedDrink = false;
        pendingDrink = null;
        pendingOrder = null;

        shakeAccumulated = 0f;
        shakeCount = 0;

        transform.localScale = originalScale;
        SetDefaultSprite();
        ReturnToStartPosition();
    }

    private void SetDefaultSprite()
    {
        if (mixerSpriteRenderer != null && defaultMixerSprite != null)
        {
            mixerSpriteRenderer.sprite = defaultMixerSprite;
        }
    }

    private void ReturnToStartPosition()
    {
        transform.position = startPosition;
    }

    private Recipe FindMatchingRecipe(Drink drink)
    {
        if (allRecipes == null) return null;

        foreach (var recipe in allRecipes)
        {
            if (recipe == null) continue;

            if (recipe.Matches(drink))
            {
                return recipe;
            }
        }
        return null;
    }

    private void PlayShakeSound()
    {
        if (shakeAudioSource != null && shakeSound != null)
        {
            shakeAudioSource.pitch = Random.Range(shakePitchMin, shakePitchMax);
            shakeAudioSource.volume = shakeVolume;
            shakeAudioSource.PlayOneShot(shakeSound, shakeVolume);
        }
    }

    private void SetBTDShaking(bool isShaking)
    {
        btdIsShaking = isShaking;

        if (!btdIsShaking)
        {
            if (btdImage != null && btdNormalSprite != null)
            {
                btdImage.sprite = btdNormalSprite;
            }
        }
        else
        {
            btdFrameTimer = 0f;
            btdUseFrameA = true;

            if (btdImage != null && btdShakeSpriteA != null)
            {
                btdImage.sprite = btdShakeSpriteA;
            }
        }
    }
}
