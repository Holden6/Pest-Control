using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UpgradeInfo
{
    public string id;
    public string displayName;
    [TextArea] public string description;
    public bool unlockedAtStart;
}

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    public List<UpgradeInfo> upgrades = new List<UpgradeInfo>();
    readonly HashSet<string> unlocked = new HashSet<string>();

    [System.Serializable]
    public class StartingItem { public string id; public int count; }
    public List<StartingItem> startingItems = new List<StartingItem>();

    readonly Dictionary<string, int> counts = new Dictionary<string, int>();

    void Awake()
    {
        Instance = this;
        foreach (var item in startingItems) counts[item.id] = item.count;
        foreach (var u in upgrades)
            if (u.unlockedAtStart) unlocked.Add(u.id);
    }

    public int GetCount(string id) => counts.TryGetValue(id, out int n) ? n : 0;

    public void Add(string id, int amount = 1)
    {
        counts[id] = GetCount(id) + amount;
    }

    public bool TryUse(string id)
    {
        int n = GetCount(id);
        if (n <= 0) return false;
        counts[id] = n - 1;
        return true;
    }

    public bool IsUnlocked(string id) => unlocked.Contains(id);

    public void Unlock(string id)
    {
        if (!unlocked.Add(id)) return; // already unlocked
        var info = upgrades.Find(u => u.id == id);
        if (FoodManager.Instance != null)
            FoodManager.Instance.RecordUpgrade(info != null ? info.displayName : id);
    }

    public List<UpgradeInfo> GetUnlocked()
    {   
        return upgrades.FindAll(u => unlocked.Contains(u.id));
    }
}