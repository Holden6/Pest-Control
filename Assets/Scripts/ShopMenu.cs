using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public enum ShopItemType { Ability, Upgrade, Consumable }

[System.Serializable]
public class ShopItem
{
    public string id;
    public string displayName;
    public ShopItemType type = ShopItemType.Upgrade;

    [Header("Ability / Consumable")]
    [TextArea] public string description;
    public int price = 10;
    public int amount = 1;

    [Header("Upgrade: price and description of tier II and III")]
    public int[] tierPrices = { 25, 50 };
    [TextArea] public string[] tierDescriptions = { "", "" };
}

public class ShopMenu : MonoBehaviour
{
    public static ShopMenu Instance { get; private set; }
    public static bool IsOpen { get; private set; }
    public static int LastClosedFrame { get; private set; } = -1;

    public GameObject panel;
    public TMP_Text coinsText;
    public TMP_Text messageText;
    public TMP_Text ownedText;
    public TMP_Text lockedText;
    public Transform rowContainer;
    public ShopItemRow rowPrefab;
    public List<ShopItem> items = new List<ShopItem>();

    static readonly string[] Roman = { "I", "II", "III" };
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
    }

    public void Open()
    {
        IsOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) playerLook.enabled = false;
        ShowMessage("");
        Refresh();
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Opened shop");
    }

    public void Close()
    {
        IsOpen = false;
        LastClosedFrame = Time.frameCount;
        panel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null) playerLook.enabled = true;
    }

    public void Refresh()
    {
        var fm = FoodManager.Instance;
        var inv = PlayerInventory.Instance;
        if (fm == null || inv == null) return;

        int coins = fm.Coins;
        if (coinsText != null) coinsText.text = $"Coins: {coins}";

        // Remove the old rows
        foreach (Transform child in rowContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        var owned = new StringBuilder();
        var locked = new StringBuilder();

        foreach (var item in items)
        {
            bool needsFirecracker = item.id == "Firecracker" || item.id == "FirecrackerDamage" || item.id == "FirecrackerCapacity";
            if (needsFirecracker && !(Player.instance != null && Player.instance.firecrackersUnlocked)) continue;

            bool needsSlingshot = item.id == "RangedDamage" || item.id == "PelletCapacity";
            if (needsSlingshot && !(Player.instance != null && Player.instance.slingshotUnlocked)) continue;
            
            switch (item.type)
            {
                case ShopItemType.Ability:
                    if (inv.IsUnlocked(item.id))
                        owned.AppendLine(item.displayName);
                    else
                        AddRow(item.displayName, item.description, item.price,
                               coins >= item.price, "Buy", item);
                    break;

                case ShopItemType.Upgrade:
                    int tier = inv.GetTier(item.id);
                    owned.AppendLine($"{item.displayName} {Roman[tier - 1]}");

                    if (tier < 3)
                    {
                        int price = item.tierPrices[tier - 1];
                        string desc = item.tierDescriptions.Length >= tier ? item.tierDescriptions[tier - 1] : "";
                        AddRow($"{item.displayName} {Roman[tier]}", desc, price,
                               coins >= price, "Buy", item);
                    }
                    for (int t = tier + 2; t <= 3; t++)
                        locked.AppendLine($"{item.displayName} {Roman[t - 1]}");
                    break;

                case ShopItemType.Consumable:
                    int have = inv.GetCount(item.id);
                    int max = inv.GetMax(item.id);
                    bool full = have >= max;
                    string name = item.displayName + (item.amount > 1 ? $" x{item.amount}" : "");
                    string haveText = max == int.MaxValue ? $"{have}" : $"{have}/{max}";
                    AddRow(name, $"{item.description}  (have {haveText})", item.price,
                           coins >= item.price && !full, full ? "Full" : "Buy", item);
                    break;
            }
        }

        if (ownedText != null) ownedText.text = owned.Length > 0 ? owned.ToString() : "Nothing yet";
        if (lockedText != null) lockedText.text = locked.Length > 0 ? locked.ToString() : "Everything unlocked!";
    }

    void AddRow(string name, string description, int price, bool canBuy, string buttonLabel, ShopItem item)
    {
        var row = Instantiate(rowPrefab, rowContainer);
        row.Setup(name, description, $"{price} coins", buttonLabel, canBuy, () => Buy(item));
    }

    public void Buy(ShopItem item)
    {
        var fm = FoodManager.Instance;
        var inv = PlayerInventory.Instance;
        if (fm == null || inv == null) return;

        switch (item.type)
        {
            case ShopItemType.Ability:
                if (inv.IsUnlocked(item.id)) return;
                if (!fm.TrySpendCoins(item.price)) { ShowMessage("Not enough coins."); return; }
                inv.Unlock(item.id);
                ShowMessage($"Unlocked {item.displayName}!");
                break;

            case ShopItemType.Upgrade:
                int tier = inv.GetTier(item.id);
                if (tier >= 3) return;
                if (!fm.TrySpendCoins(item.tierPrices[tier - 1])) { ShowMessage("Not enough coins."); return; }
                inv.SetTier(item.id, tier + 1);
                string upgradeName = $"{item.displayName} {Roman[tier]}";
                fm.RecordUpgrade(upgradeName);
                ShowMessage($"Upgraded to {upgradeName}!");
                break;

            case ShopItemType.Consumable:
                if (inv.GetCount(item.id) >= inv.GetMax(item.id)) { ShowMessage("You can't carry more."); return; }
                if (!fm.TrySpendCoins(item.price)) { ShowMessage("Not enough coins."); return; }
                inv.Add(item.id, item.amount);
                ShowMessage($"Bought {item.displayName}!");
                break;
        }
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Shop: bought " + item.displayName);
        Refresh();
    }

    void ShowMessage(string text)
    {
        if (messageText != null) messageText.text = text;
    }
}
