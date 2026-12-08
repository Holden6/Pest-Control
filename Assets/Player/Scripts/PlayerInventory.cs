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
        counts[id] = Mathf.Min(GetCount(id) + amount, GetMax(id));
    }

    public bool TryUse(string id)
    {
        int n = GetCount(id);
        if (n <= 0) return false;
        counts[id] = n - 1;
        return true;
    }

    // Abilities that your teammate's Player script tracks itself
    bool PlayerFlag(string id)
    {
        var p = Player.instance;
        if (p == null) return false;
        if (id == "Spring") return p.springUnlocked;
        if (id == "Glide") return p.glideUnlocked;
        if (id == "FirecrackerAbility") return p.firecrackersUnlocked;
        if (id == "SlingshotAbility") return p.slingshotUnlocked;
        return false;
    }

    public bool IsUnlocked(string id) => unlocked.Contains(id) || PlayerFlag(id);

    public void Unlock(string id)
    {
        if (IsUnlocked(id)) return; // already unlocked
        unlocked.Add(id);

        var p = Player.instance;
        if (p != null)
        {
            if (id == "Spring") p.springUnlocked = true;
            if (id == "Glide") p.glideUnlocked = true;
            if (id == "FirecrackerAbility") p.firecrackersUnlocked = true;
            if (id == "SlingshotAbility") p.slingshotUnlocked = true;
        }

        var info = upgrades.Find(u => u.id == id);
        if (FoodManager.Instance != null)
            FoodManager.Instance.RecordUpgrade(info != null ? info.displayName : id);
    }

    public List<UpgradeInfo> GetUnlocked()
    {
        return upgrades.FindAll(u => IsUnlocked(u.id));
    }

    //Tiered upgrades (every upgrade starts at tier 1)
    readonly Dictionary<string, int> tiers = new Dictionary<string, int>();

    [Header("Upgrade values for tier I, II, III")]
    public float[] damageMultiplier = { 1f, 1.25f, 1.5f };
    public float[] maxHealthPerTier = { 100f, 125f, 150f };
    public int[] firecrackerMax = { 3, 5, 8 };
    public int[] healKitMax = { 2, 4, 6 };
    public int[] pelletMax = { 20, 35, 50 };

    public int GetTier(string id) => tiers.TryGetValue(id, out int t) ? t : 1;

    public void SetTier(string id, int tier)
    {
        tiers[id] = Mathf.Clamp(tier, 1, 3);
        if (id == "MaxHealth") ApplyHealthTier();
    }

    public float DamageMultiplier(string upgradeId) => damageMultiplier[GetTier(upgradeId) - 1];

    public int GetMax(string itemId)
    {
        switch (itemId)
        {
            case "Firecracker": return firecrackerMax[GetTier("FirecrackerCapacity") - 1];
            case "HealKit": return healKitMax[GetTier("HealKitCapacity") - 1];
            case "Pellet": return pelletMax[GetTier("PelletCapacity") - 1];
            default: return int.MaxValue;
        }
    }

    void ApplyHealthTier()
    {
        var health = GetComponent<Health>();
        if (health == null) return;
        float newMax = maxHealthPerTier[GetTier("MaxHealth") - 1];
        float gained = newMax - health.maxHealth;
        health.maxHealth = newMax;
        if (gained > 0) health.Heal(gained); // the extra health is filled up right away
    }

    // ---------- Remember the inventory for Restart Day ----------
    class Snapshot
    {
        public Dictionary<string, int> counts;
        public Dictionary<string, int> tiers;
        public HashSet<string> unlocked;
        public bool spring, glide, firecracker, slingshot;
    }

    static Snapshot dayStartSnapshot;
    static bool restoreOnLoad;

    public static void RequestRestore()
    {
        restoreOnLoad = dayStartSnapshot != null;
    }

    public void SaveDayStart()
    {
        if (restoreOnLoad) return;   // don't overwrite while a restore is waiting
        var p = Player.instance;
        dayStartSnapshot = new Snapshot
        {
            counts = new Dictionary<string, int>(counts),
            tiers = new Dictionary<string, int>(tiers),
            unlocked = new HashSet<string>(unlocked),
            spring = p != null && p.springUnlocked,
            glide = p != null && p.glideUnlocked,
            firecracker = p != null && p.firecrackersUnlocked,
            slingshot = p != null && p.slingshotUnlocked
        };
    }

    void Start()
    {
        if (restoreOnLoad && dayStartSnapshot != null)
        {
            var s = dayStartSnapshot;
            counts.Clear();
            foreach (var kv in s.counts) counts[kv.Key] = kv.Value;
            tiers.Clear();
            foreach (var kv in s.tiers) tiers[kv.Key] = kv.Value;
            unlocked.Clear();
            unlocked.UnionWith(s.unlocked);
            

            var p = Player.instance;
            if (p != null) { p.springUnlocked = s.spring; p.glideUnlocked = s.glide; p.firecrackersUnlocked = s.firecracker; p.slingshotUnlocked = s.slingshot;}
            
            ApplyHealthTier();
        }
        restoreOnLoad = false;
    }


        // ---------- Save / Load ----------
    public void WriteTo(SaveData d)
    {
        d.itemCounts.Clear();
        foreach (var kv in counts) d.itemCounts.Add(new SavedCount { id = kv.Key, value = kv.Value });

        d.upgradeTiers.Clear();
        foreach (var kv in tiers) d.upgradeTiers.Add(new SavedCount { id = kv.Key, value = kv.Value });

        d.unlockedUpgrades = new List<string>(unlocked);

        var p = Player.instance;
        if (p != null)
        {
            d.springUnlocked = p.springUnlocked;
            d.glideUnlocked = p.glideUnlocked;
            d.firecrackersUnlocked = p.firecrackersUnlocked;
            d.slingshotUnlocked = p.slingshotUnlocked;
        }
    }

    public void LoadFrom(SaveData d)
    {
        // Old save files have no inventory data: keep the starting values then
        if (d.itemCounts != null && d.itemCounts.Count > 0)
        {
            counts.Clear();
            foreach (var c in d.itemCounts) counts[c.id] = c.value;
        }

        if (d.upgradeTiers != null)
        {
            tiers.Clear();
            foreach (var t in d.upgradeTiers) tiers[t.id] = t.value;
        }

        if (d.unlockedUpgrades != null)
        {
            unlocked.Clear();
            unlocked.UnionWith(d.unlockedUpgrades);
        }

        var p = Player.instance;
        if (p != null)
        {
            p.springUnlocked = d.springUnlocked;
            p.glideUnlocked = d.glideUnlocked;
            p.firecrackersUnlocked = d.firecrackersUnlocked;
            p.slingshotUnlocked = d.slingshotUnlocked;
        }

        ApplyHealthTier();   // re-apply the Max Health upgrade
        SaveDayStart();      // so Restart Day after loading keeps the loaded inventory
    }
}