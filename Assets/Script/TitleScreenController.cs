using System.Collections;
using UnityEngine;
using TMPro;

public class TitleScreenController : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup canvasGroup;      // Title panel canvas group
    public float fadeOutDuration = 1.0f;

    [Header("BGM")]
    public AudioSource bgmSource;        // AudioSource for music
    public AudioClip titleMusic;
    public AudioClip gameplayMusic;
    public float musicVolume = 0.8f;
    public float musicFadeTime = 1.2f;

    [Header("Game Controllers To Enable")]
    public OrderFlowController orderFlowController;

    [Header("Blinking Text")]
    public TextMeshProUGUI blinkText;    // "Click to Start" text
    public float blinkSpeed = 2.0f;      // faster -> quicker blink
    public float blinkMinAlpha = 0.2f;   // min alpha
    public float blinkMaxAlpha = 1.0f;   // max alpha

    [Header("Logo Beat Animation (Audio Reactive)")]
    public RectTransform logoRect;
    public int spectrumSamples = 64;
    public FFTWindow fftWindow = FFTWindow.BlackmanHarris;
    public float spectrumMultiplier = 80f;       // responsiveness to audio
    public float spectrumSmoothing = 10f;        // smoothing factor

    // slow idle bob
    public float idleBobAmplitude = 6f;
    public float idleBobFrequency = 0.5f;

    // small pop/scale from beat
    public float logoMoveAmplitude = 8f;
    public float logoScaleAmplitude = 0.04f;
    public float logoBaseScale = 1.0f;

    private float[] spectrumData;
    private float currentBeatValue = 0f;

    private bool waitingForClick = true;
    private bool isFadingOut = false;

    private Color blinkBaseColor;
    private Vector3 logoInitialPos;

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        if (orderFlowController != null)
            orderFlowController.enabled = false;

        if (blinkText != null)
            blinkBaseColor = blinkText.color;

        if (logoRect != null)
            logoInitialPos = logoRect.anchoredPosition;

        // ????????????? spectrum
        spectrumData = new float[spectrumSamples];
    }

    private void Start()
    {
        // ???????? title ?????
        if (bgmSource != null && titleMusic != null)
        {
            bgmSource.clip = titleMusic;
            bgmSource.loop = true;
            bgmSource.volume = musicVolume;
            bgmSource.Play();
        }
    }

    private void Update()
    {
        if (!isFadingOut)
        {
            UpdateBlinkingText();
            UpdateLogoAnimation();
        }

        if (!waitingForClick || isFadingOut)
            return;

        // ???????????? ???????????????????
        if (Input.GetMouseButtonDown(0) || Input.anyKeyDown)
        {
            waitingForClick = false;
            StartCoroutine(FadeOutAndStartGame());
        }
    }

    // ================= BLINKING TEXT =================

    private void UpdateBlinkingText()
    {
        if (blinkText == null) return;

        // ??????? (??? bgm ??????? Time.time ?????)
        float t = (bgmSource != null && bgmSource.isPlaying)
            ? bgmSource.time
            : Time.time;

        // ???????? 0-1???? PingPong
        float ping = Mathf.PingPong(t * blinkSpeed, 1f);

        // map ????????????? blinkMinAlpha - blinkMaxAlpha
        float a = Mathf.Lerp(blinkMinAlpha, blinkMaxAlpha, ping);

        Color c = blinkBaseColor;
        c.a = a;
        blinkText.color = c;
    }

    // ================= LOGO ANIMATION =================

    private void UpdateLogoAnimation()
    {
        if (logoRect == null) return;

        // slow idle bob
        float idleY = Mathf.Sin(Time.time * idleBobFrequency * Mathf.PI * 2f) * idleBobAmplitude;

        float beatLevel = 0f;

        // ????????????????? -> ???? spectrum ?????
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.GetSpectrumData(spectrumData, 0, fftWindow);

            // ?????????? ? ???? 0-7 ???????? average
            int sampleCount = Mathf.Min(8, spectrumSamples);
            float sum = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                sum += spectrumData[i];
            }

            float average = sum / sampleCount;
            float targetBeat = Mathf.Clamp01(average * spectrumMultiplier);

            // smooth ??????????? ?
            currentBeatValue = Mathf.Lerp(
                currentBeatValue,
                targetBeat,
                Time.deltaTime * spectrumSmoothing
            );

            // easing: ????????? ? ???????????????? / ???????????????????
            beatLevel = Mathf.Sqrt(currentBeatValue); // ???? Mathf.Pow(currentBeatValue, 0.5f);
        }

        // ??? idle + beat
        float offsetY = idleY + beatLevel * logoMoveAmplitude;
        float scaleOffset = beatLevel * logoScaleAmplitude;
        float finalScale = logoBaseScale + scaleOffset;

        logoRect.anchoredPosition = logoInitialPos + new Vector3(0f, offsetY, 0f);
        logoRect.localScale = new Vector3(finalScale, finalScale, 1f);
    }



    // ================= FADE OUT & START GAME =================

    private IEnumerator FadeOutAndStartGame()
    {
        if (orderFlowController != null)
        {
            orderFlowController.enabled = true;
            orderFlowController.BeginGame();
        }

        isFadingOut = true;

        float t = 0f;
        float startAlpha = canvasGroup != null ? canvasGroup.alpha : 1f;

        float startVol = bgmSource != null ? bgmSource.volume : 1f;

        // ------------------ FADE OUT UI + MUSIC ------------------
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(fadeOutDuration, 0.01f);

            float fade = Mathf.Lerp(1f, 0f, t);

            // Fade UI
            if (canvasGroup != null)
                canvasGroup.alpha = fade;

            // Fade title music
            if (bgmSource != null)
                bgmSource.volume = Mathf.Lerp(startVol, 0f, t);

            yield return null;
        }

        // Make sure they reach zero
        if (canvasGroup != null) canvasGroup.alpha = 0f;
        if (bgmSource != null)
        {
            bgmSource.volume = 0f;
            bgmSource.Stop();
        }

        // ------------------ START GAMEPLAY MUSIC ------------------
        if (bgmSource != null && gameplayMusic != null)
        {
            bgmSource.clip = gameplayMusic;
            bgmSource.loop = true;
            bgmSource.volume = 0f;  // fade-in from zero
            bgmSource.Play();

            // fade-in gameplay BGM
            float vt = 0f;
            while (vt < 1f)
            {
                vt += Time.deltaTime / Mathf.Max(musicFadeTime, 0.01f);
                bgmSource.volume = Mathf.Lerp(0f, musicVolume, vt);
                yield return null;
            }
        }

        gameObject.SetActive(false);
    }


}
