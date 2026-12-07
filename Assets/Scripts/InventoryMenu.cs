using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public GameObject panel;
    public TMP_Text progressText;
    public TMP_Text currencyText;
    public TMP_Text itemsText;
    public TMP_Text upgradesText;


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
        if (PauseMenu.IsPaused || DayResultsScreen.IsOpen || DialogueBox.IsOpen || MapMenu.IsOpen || ShopMenu.IsOpen) return;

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
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Opened inventory");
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
        {
            string timeInfo = fm.DayActive ? $"Time left: {t / 60}:{t % 60:00}" : "At home";
            progressText.text = $"Day {fm.CurrentDay}  -  {timeInfo}\n" +
                                $"Cheese: {fm.Cheese} / {fm.dailyQuota}  ({quotaStatus})";
        }

        if (currencyText != null)
            currencyText.text = $"Coins: {fm.Coins}\n" +
                            $"Spare cheese: {fm.Surplus}  (worth {fm.Surplus * fm.coinsPerCheese} coins at end of day)";

        if (itemsText != null)
        {
            var inv = PlayerInventory.Instance;
            int firecrackers = inv != null ? inv.GetCount("Firecracker") : 0;
            int healKits = inv != null ? inv.GetCount("HealKit") : 0;

            bool fcUnlocked = Player.instance != null && Player.instance.firecrackersUnlocked;
            string fcLine = fcUnlocked ? $"Firecrackers: {firecrackers}\n" : "";

            bool slingUnlocked = Player.instance != null && Player.instance.slingshotUnlocked;
            string pelletLine = slingUnlocked ? "Pellets: unlimited\n" : "";

            itemsText.text = fcLine + pelletLine + $"Heal kits: {healKits}";
        }

        if (upgradesText != null && PlayerInventory.Instance != null)
        {
            var list = PlayerInventory.Instance.GetUnlocked();
            if (list.Count == 0)
            {
                upgradesText.text = "No upgrades yet";
            }
            else
            {       
                var sb = new System.Text.StringBuilder();
                foreach (var u in list)
                {
                    string status = (u.id == "Spring" && Player.instance != null && Player.instance.springActive)
                                    ? "  <color=#FFD54A>(equipped)</color>" : "";
                    sb.AppendLine($"<b>{u.displayName}</b>{status}  <size=80%>{u.description}</size>");
                }
                upgradesText.text = sb.ToString();
            }
        }
    }
}