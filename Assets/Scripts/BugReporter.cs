using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BugReporter : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    public static int LastClosedFrame { get; private set; } = -1;

    public GameObject panel;
    public TMP_InputField descriptionInput;
    public TMP_Text confirmText;
    public float confirmSeconds = 3f;

    Texture2D screenshot;
    string bugId;
    float prevTimeScale = 1f;
    CursorLockMode prevLock;
    bool prevCursorVisible;
    bool prevLookEnabled;
    float confirmTimer;
    PlayerLook playerLook;
    readonly List<InputAction> disabledActions = new List<InputAction>();

    void Start()
    {
        panel.SetActive(false);
        IsOpen = false;
        if (confirmText != null) confirmText.text = "";
        playerLook = FindFirstObjectByType<PlayerLook>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (confirmTimer > 0f)
        {
            confirmTimer -= Time.unscaledDeltaTime;
            if (confirmTimer <= 0f && confirmText != null) confirmText.text = "";
        }

        if (IsOpen)
        {
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Submit();
            else if (kb.escapeKey.wasPressedThisFrame) Cancel();
            return;
        }

        if (kb.bKey.wasPressedThisFrame) StartCoroutine(Open());
    }

    IEnumerator Open()
    {
        IsOpen = true;
        yield return new WaitForEndOfFrame();             // capture the game before the box appears
        screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        bugId = "BUG-" + System.DateTime.Now.ToString("MMdd-HHmmss");

        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        prevLock = Cursor.lockState;
        prevCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) { prevLookEnabled = playerLook.enabled; playerLook.enabled = false; }
        DisableGameplayInput();

        panel.SetActive(true);
        descriptionInput.text = "";
        descriptionInput.ActivateInputField();
    }

    void Submit()
    {
        string folder = Path.Combine(Application.persistentDataPath, "BugReports");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, bugId + ".png"), screenshot.EncodeToPNG());
        File.WriteAllText(Path.Combine(folder, bugId + ".txt"), BuildReport(descriptionInput.text));
        Debug.Log("Bug report saved to " + folder);

        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Bug report " + bugId);

        Destroy(screenshot);
        Close();
        ShowConfirm($"Bug report {bugId} saved. Thank you!");
    }

    void Cancel()
    {
        if (screenshot != null) Destroy(screenshot);
        Close();
        ShowConfirm("Bug report cancelled.");
    }

    void Close()
    {
        IsOpen = false;
        LastClosedFrame = Time.frameCount;
        panel.SetActive(false);
        Time.timeScale = prevTimeScale;
        Cursor.lockState = prevLock;
        Cursor.visible = prevCursorVisible;
        if (playerLook != null) playerLook.enabled = prevLookEnabled;
        RestoreInput();
    }

    // Switch off every gameplay action (movement, combat, spring...) while typing
    void DisableGameplayInput()
    {
        disabledActions.Clear();
        foreach (var action in InputSystem.ListEnabledActions())
        {
            if (action.actionMap != null && action.actionMap.name == "UI") continue;
            disabledActions.Add(action);
        }
        foreach (var action in disabledActions) action.Disable();
    }

    void RestoreInput()
    {
        foreach (var action in disabledActions) action.Enable();
        disabledActions.Clear();
    }

    void ShowConfirm(string message)
    {
        if (confirmText == null) return;
        confirmText.text = message;
        confirmTimer = confirmSeconds;
    }

    string BuildReport(string description)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Bug ID: {bugId}");
        sb.AppendLine($"Reported: {System.DateTime.Now}");
        sb.AppendLine($"Description: {(string.IsNullOrWhiteSpace(description) ? "(none)" : description.Trim())}");
        sb.AppendLine();
        sb.AppendLine($"Scene: {SceneManager.GetActiveScene().name}");
        sb.AppendLine($"Session time: {Time.realtimeSinceStartup:F0} s");

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            sb.AppendLine($"Player position: {player.transform.position}");
            var health = player.GetComponent<Health>();
            if (health != null) sb.AppendLine($"Health: {health.CurrentHealth:F0} / {health.maxHealth:F0}");
        }

        var fm = FoodManager.Instance;
        if (fm != null)
        {
            sb.AppendLine($"Day: {fm.CurrentDay}, time left: {fm.TimeLeft:F0} s");
            sb.AppendLine($"Cheese: {fm.Cheese} / {fm.dailyQuota}, coins: {fm.Coins}");
        }

        var inv = PlayerInventory.Instance;
        if (inv != null)
            sb.AppendLine($"Firecrackers: {inv.GetCount("Firecracker")}, heal kits: {inv.GetCount("HealKit")}");

        sb.AppendLine($"Version: {Application.version} on {SystemInfo.operatingSystem}");
        return sb.ToString();
    }
}
