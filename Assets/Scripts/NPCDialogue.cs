using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NPCDialogue : MonoBehaviour
{
    public string npcName = "Old Mouse";
    [TextArea(2, 4)] public string[] lines;

    [Header("Optional: different lines once an upgrade is unlocked")]
    public string unlockedUpgradeId = "";
    [TextArea(2, 4)] public string[] linesWhenUnlocked;

    [Header("Ending")]
    public bool returnToMenuAfter;
    public string mainMenuScene = "Start_Menu_UI";
    public float delayBeforeMenu = 1f;

    bool talking;

    public GameObject promptUI;
    public TMP_Text promptText;

    InputAction interact;
    bool playerInRange;

    void Start()
    {
        if (InputSystem.actions != null)
            interact = InputSystem.actions.FindAction("Interact");
        ShowPrompt(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player")) playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            playerInRange = false;
            ShowPrompt(false);
        }
    }

    void Update()
    {
        // Ending: when this NPC's dialogue has closed, go to the menu
        if (talking && !DialogueBox.IsOpen)
        {
            talking = false;
            if (returnToMenuAfter) StartCoroutine(GoToMenu());
        }

        if (!playerInRange) return;

        bool busy = DialogueBox.IsOpen || PauseMenu.IsPaused
                    || InventoryMenu.IsOpen || DayResultsScreen.IsOpen || ShopMenu.IsOpen || BugReporter.IsOpen;
        ShowPrompt(!busy);
        if (busy) return;

        // Don't reopen on the same E press that closed the box
        if (Time.frameCount == DialogueBox.LastClosedFrame) return;

        if (interact != null && interact.WasPressedThisFrame() && DialogueBox.Instance != null)
        {
            DialogueBox.Instance.Show(npcName, CurrentLines());
            talking = true;
        }
    }

    void ShowPrompt(bool on)
    {
        if (promptUI != null && promptUI.activeSelf != on) promptUI.SetActive(on);
        if (on && promptText != null) promptText.text = $"Press E to talk to {npcName}";
    }

    string[] CurrentLines()
    {
        bool hasAlt = unlockedUpgradeId != "" && linesWhenUnlocked != null && linesWhenUnlocked.Length > 0;
        if (!hasAlt) return lines;

        bool unlocked = WorldFlags.Has(unlockedUpgradeId)
            || (PlayerInventory.Instance != null && PlayerInventory.Instance.IsUnlocked(unlockedUpgradeId));
        return unlocked ? linesWhenUnlocked : lines;
    }

    System.Collections.IEnumerator GoToMenu()
    {
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Game completed");
        yield return new WaitForSecondsRealtime(delayBeforeMenu);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuScene);
    }   
}
