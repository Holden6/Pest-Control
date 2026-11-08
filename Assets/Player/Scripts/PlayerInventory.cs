using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }

    [System.Serializable]
    public class StartingItem { public string id; public int count; }
    public List<StartingItem> startingItems = new List<StartingItem>();

    readonly Dictionary<string, int> counts = new Dictionary<string, int>();

    void Awake()
    {
        Instance = this;
        foreach (var item in startingItems) counts[item.id] = item.count;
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
}