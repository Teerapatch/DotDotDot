using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panelRoot;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public GameObject nextIndicator;

    [Header("Typewriter Settings")]
    public float charsPerSecond = 40f;
    public KeyCode advanceKey = KeyCode.Space;
    public bool useMouseClick = true;

    [Header("Typing SFX")]
    public AudioSource audioSource;
    public AudioClip typeSound;
    public float typeSoundVolume = 0.4f;
    public float typeSoundPitchMin = 0.95f;
    public float typeSoundPitchMax = 1.05f;
    public int charsPerSound = 2;

    private readonly Queue<string> lineQueue = new Queue<string>();

    private bool isConversationActive = false;
    private bool isTyping = false;
    private string currentLine = "";
    private Coroutine typingCoroutine;

    private System.Action onConversationFinished;   // callback ??????

    private int typedCharsCount = 0;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (nextIndicator != null)
            nextIndicator.SetActive(false);
    }

    private void Update()
    {
        if (!isConversationActive) return;

        bool pressed = Input.GetKeyDown(advanceKey) ||
                       (useMouseClick && Input.GetMouseButtonDown(0));

        if (!pressed) return;

        if (isTyping)
        {
            SkipTyping();
        }
        else
        {
            ShowNextLine();
        }
    }

    // ================= PUBLIC API =================

    public void ShowLines(string speakerName, IEnumerable<string> lines, System.Action onFinished = null)
    {
        Debug.Log($"DialogueUI.ShowLines: speaker={speakerName}");

        // ?? ??????? state ??????????????????????????????
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        lineQueue.Clear();
        isTyping = false;
        isConversationActive = false;

        onConversationFinished = onFinished;

        if (lines != null)
        {
            foreach (var line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                    lineQueue.Enqueue(line);
            }
        }

        if (lineQueue.Count == 0)
        {
            Debug.Log("DialogueUI.ShowLines: no lines -> invoke callback immediately.");
            onConversationFinished?.Invoke();
            onConversationFinished = null;
            return;
        }

        isConversationActive = true;

        if (panelRoot != null)
            panelRoot.SetActive(true);

        if (nameText != null)
            nameText.text = speakerName;

        ShowNextLine();
    }

    // ================= INTERNAL FLOW =================

    private void ShowNextLine()
    {
        if (lineQueue.Count == 0)
        {
            Debug.Log("DialogueUI.ShowNextLine: no more lines -> EndConversation()");
            EndConversation();
            return;
        }

        currentLine = lineQueue.Dequeue();

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLineCoroutine(currentLine));
    }

    private IEnumerator TypeLineCoroutine(string line)
    {
        isTyping = true;
        typedCharsCount = 0;

        if (nextIndicator != null)
            nextIndicator.SetActive(false);

        if (dialogueText != null)
            dialogueText.text = "";

        float delay = 1f / Mathf.Max(charsPerSecond, 0.001f);

        foreach (char c in line)
        {
            if (dialogueText != null)
                dialogueText.text += c;

            typedCharsCount++;

            if (typeSound != null && audioSource != null && charsPerSound > 0)
            {
                if (typedCharsCount % charsPerSound == 0)
                {
                    audioSource.pitch = Random.Range(typeSoundPitchMin, typeSoundPitchMax);
                    audioSource.PlayOneShot(typeSound, typeSoundVolume);
                }
            }

            yield return new WaitForSeconds(delay);
        }

        isTyping = false;

        if (nextIndicator != null)
            nextIndicator.SetActive(true);
    }

    private void SkipTyping()
    {
        if (!isTyping) return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;
        isTyping = false;

        if (dialogueText != null)
            dialogueText.text = currentLine;

        if (nextIndicator != null)
            nextIndicator.SetActive(true);
    }

    private void EndConversation()
    {
        Debug.Log("DialogueUI.EndConversation: invoke callback and reset");

        isConversationActive = false;
        isTyping = false;

        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (nextIndicator != null)
            nextIndicator.SetActive(false);

        var cb = onConversationFinished;
        onConversationFinished = null;

        cb?.Invoke();
    }
}
