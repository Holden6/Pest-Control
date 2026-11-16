using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public GameObject panel;
    public TMP_Text progressText;
    public TMP_Text currencyText;


    InputAction inventoryAction;
    PlayerLook playerLook;

    void Start()
    {
        panel.SetActive(false);
        IsOpen = false;
        playerLook = FindFirstObjectByType<PlayerLook>();
        if (InputSystem.actions != null)
            inventoryAction = InputSystem.actions.FindAction("Inventory");
    }

    void Update()
    {
        if (PauseMenu.IsPaused || DayResultsScreen.IsOpen) return;

        bool pressed = inventoryAction != null
            ? inventoryAction.WasPressedThisFrame()
            : Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame;

        if (pressed)
        {
            if (IsOpen) Close();
            else Open();
        }
    }

    public void Open()
    {
        IsOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) playerLook.enabled = false;
        Refresh();
    }

    public void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null) playerLook.enabled = true;
    }

    void Refresh()
    {
        var fm = FoodManager.Instance;
        if (fm == null) return;

        int t = Mathf.CeilToInt(Mathf.Max(0, fm.TimeLeft));
        string quotaStatus = fm.Cheese >= fm.dailyQuota
            ? "Quota met!"
            : $"{fm.dailyQuota - fm.Cheese} more to go";

        if (progressText != null)
            progressText.text = $"Day {fm.CurrentDay}  -  Time left: {t / 60}:{t % 60:00}\n" +
                            $"Cheese: {fm.Cheese} / {fm.dailyQuota}  ({quotaStatus})";

        if (currencyText != null)
            currencyText.text = $"Coins: {fm.Coins}\n" +
                            $"Spare cheese: {fm.Surplus}  (sells for {fm.Surplus * fm.coinsPerCheese} coins)";
    }
}