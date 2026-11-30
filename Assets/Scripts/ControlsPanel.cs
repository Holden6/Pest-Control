using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsPanel : MonoBehaviour
{
    public GameObject panel;
    public GameObject hint;
    public bool pauseWhenOpen = true;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (PauseMenu.IsPaused || DayResultsScreen.IsOpen || InventoryMenu.IsOpen || DialogueBox.IsOpen || MapMenu.IsOpen || ShopMenu.IsOpen || BugReporter.IsOpen) return;
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
            Toggle();
    }

    public void Toggle()
    {
        bool open = !panel.activeSelf;
        panel.SetActive(open);
        if (pauseWhenOpen) Time.timeScale = open ? 0f : 1f;
        if (hint != null) hint.SetActive(!open);
        if (open && MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Opened controls (H)");
    }
}

