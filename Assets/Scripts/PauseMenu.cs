using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    public GameObject pausePanel;
    public GameObject settingsPanel;
    public string mainMenuScene = "Start_Menu_UI";

    InputAction pauseAction;
    PlayerLook playerLook;

    void Start()
    {
        pausePanel.SetActive(false);
        IsPaused = false;
        playerLook = FindFirstObjectByType<PlayerLook>();
        pauseAction = InputSystem.actions != null ? InputSystem.actions.FindAction("Pause") : null;
    }

    void Update()
    {
        if (BugReporter.IsOpen || Time.frameCount == BugReporter.LastClosedFrame) return;
        
        if (InventoryMenu.IsOpen)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                FindFirstObjectByType<InventoryMenu>().Close();
            return;
        }

        if (MapMenu.IsOpen)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                FindFirstObjectByType<MapMenu>().Close();
            return;
        }

        if (ShopMenu.IsOpen)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                ShopMenu.Instance.Close();
            return;
        }

        if (DayResultsScreen.IsOpen || DialogueBox.IsOpen) return;
        bool pressed = pauseAction != null
            ? pauseAction.WasPressedThisFrame()
            : Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (!pressed) return;

        if (settingsPanel != null && settingsPanel.activeSelf) settingsPanel.SetActive(false);
        else if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) playerLook.enabled = false;
    }

    public void Resume()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null) playerLook.enabled = true;
    }

    public void RestartDay()
    {
        IsPaused = false;
        FoodManager.Instance.RestartDay();
    }

    public void EndDay()
    {
        Resume();
        FoodManager.Instance.TeleportHome();
        FoodManager.Instance.EndDay();
    }   

    public void QuitToMainMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}