using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class NPCDialogue : MonoBehaviour
{
    public string npcName = "Old Mouse";
    [TextArea(2, 4)] public string[] lines;

    [Header("Optional: different lines once an upgrade is unlocked")]
    public string unlockedUpgradeId = "";
    [TextArea(2, 4)] public string[] linesWhenUnlocked;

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
        if (!playerInRange) return;

        bool busy = DialogueBox.IsOpen || PauseMenu.IsPaused
                    || InventoryMenu.IsOpen || DayResultsScreen.IsOpen || ShopMenu.IsOpen || BugReporter.IsOpen;
        ShowPrompt(!busy);
        if (busy) return;

        // Don't reopen on the same E press that closed the box
        if (Time.frameCount == DialogueBox.LastClosedFrame) return;

        if (interact != null && interact.WasPressedThisFrame() && DialogueBox.Instance != null)
            DialogueBox.Instance.Show(npcName, CurrentLines());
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
}
