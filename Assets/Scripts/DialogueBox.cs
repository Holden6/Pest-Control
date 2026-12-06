using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueBox : MonoBehaviour
{
    public static DialogueBox Instance { get; private set; }
    public static bool IsOpen { get; private set; }
    public static int LastClosedFrame { get; private set; } = -1;

    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject continueHint;
    public float charsPerSecond = 40f;
    public bool pauseGame = true;
    string[] speakers;

    string[] lines;
    int index;
    bool typing;
    int openedFrame;
    Coroutine typeRoutine;
    InputAction interact;
    PlayerLook playerLook;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        panel.SetActive(false);
        IsOpen = false;
        playerLook = FindFirstObjectByType<PlayerLook>();
        if (InputSystem.actions != null)
            interact = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        // Ignore the E press that opened the box
        if (!IsOpen || Time.frameCount == openedFrame) return;

        if (BugReporter.IsOpen) return;

        bool pressed = (interact != null && interact.WasPressedThisFrame())
                       || (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame);
        if (pressed) Advance();
    }

    void Open(string speaker, string[] dialogueLines)
    {
        if (dialogueLines == null || dialogueLines.Length == 0) return;

        lines = dialogueLines;
        index = 0;
        IsOpen = true;
        openedFrame = Time.frameCount;

        panel.SetActive(true);
        if (nameText != null) nameText.text = speaker;
        if (pauseGame) Time.timeScale = 0f;
        if (playerLook != null) playerLook.enabled = false;

        ShowLine();
    }

    public void Show(string speaker, string[] dialogueLines)
    {
        speakers = null;                 // one NPC talking, as before
        Open(speaker, dialogueLines);
    }

    public void ShowConversation(string[] speakerNames, string[] dialogueLines)
    {
        speakers = speakerNames;         // a different name per line
        Open(speakerNames.Length > 0 ? speakerNames[0] : "", dialogueLines);
    }

    void ShowLine()
    {
        if (speakers != null && index < speakers.Length && nameText != null)
        nameText.text = speakers[index];
        if (typeRoutine != null) StopCoroutine(typeRoutine);
        typeRoutine = StartCoroutine(TypeLine(lines[index]));
    }

    IEnumerator TypeLine(string line)
    {
        typing = true;
        if (continueHint != null) continueHint.SetActive(false);

        bodyText.text = line;
        bodyText.maxVisibleCharacters = 0;
        bodyText.ForceMeshUpdate();
        int total = bodyText.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            bodyText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(1f / charsPerSecond);
        }
        FinishTyping();
    }

    void FinishTyping()
    {
        typing = false;
        bodyText.maxVisibleCharacters = int.MaxValue;
        if (continueHint != null) continueHint.SetActive(true);
    }

    public void Advance()
    {
        if (typing)
        {
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            FinishTyping();
            return;
        }

        index++;
        if (index >= lines.Length) Close();
        else ShowLine();
    }

    public void Close()
    {
        if (typeRoutine != null) StopCoroutine(typeRoutine);
        IsOpen = false;
        LastClosedFrame = Time.frameCount;
        panel.SetActive(false);
        if (pauseGame) Time.timeScale = 1f;
        if (playerLook != null) playerLook.enabled = true;
    }
}