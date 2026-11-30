using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MetricsTracker : MonoBehaviour
{
    public static MetricsTracker Instance { get; private set; }

    public float autosaveSeconds = 60f;

    readonly Dictionary<string, int> counts = new Dictionary<string, int>();
    readonly List<string> events = new List<string>();
    readonly HashSet<InputAction> hookedActions = new HashSet<InputAction>();

    float sessionStart;
    float firstCheeseTime = -1f;
    float autosaveTimer;
    float inputCheckTimer;
    string filePath;
    Health hookedHealth;
    FoodManager hookedFoodManager;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject); // one tracker for the whole session, across scenes

        sessionStart = Time.realtimeSinceStartup;
        string folder = Path.Combine(Application.persistentDataPath, "Metrics");
        Directory.CreateDirectory(folder);
        filePath = Path.Combine(folder, $"metrics_{System.DateTime.Now:yyyyMMdd_HHmmss}.txt");

        FoodPickup.OnCollected += OnCheeseCollected;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Event("Session started in " + SceneManager.GetActiveScene().name);
    }

    void Start()
    {
        HookScene();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        FoodPickup.OnCollected -= OnCheeseCollected;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        inputCheckTimer -= dt;
        if (inputCheckTimer <= 0f) { HookInputActions(); inputCheckTimer = 5f; }

        autosaveTimer += dt;
        if (autosaveTimer >= autosaveSeconds) { autosaveTimer = 0f; Save(); }
    }

    void OnApplicationQuit()
    {
        Event("Session ended");
        Save();
        Debug.Log("Metrics saved to " + filePath);
    }

    // ---------- Public: other scripts call these ----------

    public void Count(string key)
    {
        counts.TryGetValue(key, out int n);
        counts[key] = n + 1;
    }

    public void Event(string text)
    {
        events.Add($"[{FormatTime(Time.realtimeSinceStartup - sessionStart)}] {text}");
    }

    // ---------- Automatic hooks ----------

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Event("Scene loaded: " + scene.name);
        HookScene();
    }

    void HookScene()
    {
        HookInputActions();

        var player = GameObject.FindGameObjectWithTag("Player");
        var health = player != null ? player.GetComponent<Health>() : null;
        if (health != null && health != hookedHealth)
        {
            hookedHealth = health;
            health.healthReduced.AddListener(() => Count("Times hurt"));
            health.healthEmptied.AddListener(OnPlayerDied);
        }

        var fm = FoodManager.Instance;
        if (fm != null && fm != hookedFoodManager)
        {
            hookedFoodManager = fm;
            fm.OnDayEnded.AddListener(OnDayEnded);
        }
    }

    void HookInputActions()
    {
        foreach (var action in InputSystem.ListEnabledActions())
        {
            if (hookedActions.Contains(action)) continue;
            if (action.actionMap != null && action.actionMap.name == "UI") continue;
            if (action.type != InputActionType.Button) continue; // skips Move and Look

            hookedActions.Add(action);
            string actionName = action.name;
            action.performed += _ => Count("Input: " + actionName);
        }
    }

    void OnCheeseCollected(FoodPickup food)
    {
        Count("Cheese collected");
        if (firstCheeseTime < 0f)
        {
            firstCheeseTime = Time.realtimeSinceStartup - sessionStart;
            Event("First cheese collected");
        }
    }

    void OnDayEnded(bool quotaMet)
    {
        var fm = FoodManager.Instance;
        Count(quotaMet ? "Days: quota met" : "Days: quota missed");
        if (fm != null)
            Event($"Day {fm.CurrentDay} ended: {fm.CheeseCollectedToday} cheese, " +
                  $"quota {fm.dailyQuota} {(quotaMet ? "MET" : "MISSED")}, coins {fm.Coins}");
    }

    void OnPlayerDied()
    {
        Count("Deaths");
        var fm = FoodManager.Instance;
        Event(fm != null ? $"Player died on day {fm.CurrentDay}" : "Player died");
    }

    // ---------- Writing the file ----------

    public void Save()
    {
        var sb = new StringBuilder();
        sb.AppendLine("PEST CONTROL - PLAYTEST METRICS");
        sb.AppendLine($"Date: {System.DateTime.Now}");
        sb.AppendLine($"Session length: {FormatTime(Time.realtimeSinceStartup - sessionStart)}");
        sb.AppendLine($"Time to first cheese: {(firstCheeseTime < 0f ? "never" : FormatTime(firstCheeseTime))}");
        sb.AppendLine();
        sb.AppendLine("COUNTS");
        foreach (var kv in counts.OrderBy(k => k.Key))
            sb.AppendLine($"  {kv.Key}: {kv.Value}");
        sb.AppendLine();
        sb.AppendLine("TIMELINE");
        foreach (var e in events)
            sb.AppendLine("  " + e);

        File.WriteAllText(filePath, sb.ToString());
    }

    static string FormatTime(float seconds)
    {
        int s = Mathf.FloorToInt(seconds);
        return $"{s / 60:00}:{s % 60:00}";
    }
}
