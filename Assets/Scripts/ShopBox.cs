using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopBox : MonoBehaviour
{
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

        bool busy = ShopMenu.IsOpen || DialogueBox.IsOpen || PauseMenu.IsPaused
                    || InventoryMenu.IsOpen || MapMenu.IsOpen || DayResultsScreen.IsOpen || BugReporter.IsOpen;
        ShowPrompt(!busy);
        if (busy || Time.frameCount == ShopMenu.LastClosedFrame) return;

        if (interact != null && interact.WasPressedThisFrame() && ShopMenu.Instance != null)
            ShopMenu.Instance.Open();
    }

    void ShowPrompt(bool on)
    {
        if (promptUI != null && promptUI.activeSelf != on) promptUI.SetActive(on);
        if (on && promptText != null) promptText.text = "Press E to open the shop";
    }
}