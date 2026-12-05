using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FoodManager : MonoBehaviour
{
    public static FoodManager Instance { get; private set; }

    [Header("Day settings")]
    public int dailyQuota = 5;
    public int quotaIncreasePerDay = 1;
    public float dayLengthSeconds = 120f;
    public bool TimerRunning { get; private set; } = true;
    public string CurrentRoom { get; private set; } = "";

    [Header("Shop")]
    public int coinsPerCheese = 5;
    public int startingCoins = 0;

    public int CurrentDay { get; private set; } = 1;
    public int Cheese { get; private set; }
    public int Coins { get; private set; }
    public float TimeLeft { get; private set; }
    public int Surplus => Mathf.Max(0, Cheese - dailyQuota);
    public int DayStartCheese => savedCheese;
    public int DayStartCoins => savedCoins;

    public int CheeseCollectedToday { get; private set; }
    public List<string> UpgradesToday { get; } = new List<string>();

    public UnityEvent OnFoodChanged;
    public UnityEvent<bool> OnDayEnded; // true = quota met

    bool dayOver;

    // Values from the start of the day, used by Restart Day
    static bool restoreDayStart;
    static int savedDay, savedQuota, savedCheese, savedCoins;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Coins = startingCoins;

        SaveData loaded = null;

        if (restoreDayStart)
        {
            CurrentDay = savedDay;
            dailyQuota = savedQuota;
            Cheese = savedCheese;
            Coins = savedCoins;
            restoreDayStart = false;
        }
        else if (SaveSystem.PendingLoad != null)
        {
            loaded = SaveSystem.PendingLoad;
            CurrentDay = loaded.day;
            dailyQuota = loaded.quota;
            Cheese = loaded.cheese;
            Coins = loaded.coins;
            CheeseCollectedToday = loaded.cheeseCollectedToday;
        }

        SaveDayStart();

       
        if (loaded != null)
        {
            savedCheese = loaded.dayStartCheese;
            savedCoins = loaded.dayStartCoins;
        }   

        float loadedTime = SaveSystem.PendingLoad != null ? SaveSystem.PendingLoad.timeLeft : 0f;
        TimeLeft = loadedTime > 0f ? loadedTime : dayLengthSeconds;
    }

    void OnEnable()
    {
        FoodPickup.OnCollected += HandleFoodCollected;
    }

    void OnDisable()
    {
        FoodPickup.OnCollected -= HandleFoodCollected;
    }

    void HandleFoodCollected(FoodPickup food)
    {
        AddCheese(food.value);
    }

    void Update()
    {
        if (dayOver) return;

        UpdateRoom();
        if (!TimerRunning) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f) EndDay();
    }

    void UpdateRoom()
    {
        var player = Player.instance;
        if (player == null) { TimerRunning = true; return; }

        var zone = RoomZone.At(player.transform.position);
        TimerRunning = zone == null || zone.dayTimerRuns; // outside every zone, the timer runs
        string room = zone != null ? zone.roomName : "";

        if (room != CurrentRoom)
        {
            CurrentRoom = room;
            if (room != "" && MetricsTracker.Instance != null)
                MetricsTracker.Instance.Event("Entered " + room);
        }
    }

    //Cheese

    public void AddCheese(int amount = 1)
    {
        Cheese += amount;
        CheeseCollectedToday += amount;
        OnFoodChanged?.Invoke();
    }

    //Coins

    // Sells all cheese above the quota. Returns the coins earned.
    public int SellSurplus()
    {
        int surplus = Surplus;
        if (surplus <= 0) return 0;

        Cheese -= surplus;
        int earned = surplus * coinsPerCheese;
        Coins += earned;
        OnFoodChanged?.Invoke();
        return earned;
    }

    public void AddCoins(int amount)
    {
        Coins += amount;
        OnFoodChanged?.Invoke();
    }

    public bool TrySpendCoins(int cost)
    {
        if (cost > Coins) return false;
        Coins -= cost;
        OnFoodChanged?.Invoke();
        return true;
    }

    //Upgrades

    public void RecordUpgrade(string upgradeName)
    {
        UpgradesToday.Add(upgradeName);
    }

    //Day flow

    public void EndDay()
    {
        if (dayOver) return;
        dayOver = true;

        bool quotaMet = Cheese >= dailyQuota;
        var results = new DayResults
        {
            day = CurrentDay,
            quota = dailyQuota,
            collected = CheeseCollectedToday,
            quotaMet = quotaMet,
            spare = quotaMet ? Cheese - dailyQuota : 0,
            upgrades = new List<string>(UpgradesToday)
        };

        OnDayEnded?.Invoke(quotaMet);

        if (quotaMet)
        {
            Cheese -= dailyQuota;

            // Sell all leftover cheese automatically
            int earned = Cheese * coinsPerCheese;
            Coins += earned;
            results.coinsEarned = earned;
            Cheese = 0;

            CurrentDay++;
            dailyQuota += quotaIncreasePerDay;
            TimeLeft = dayLengthSeconds;
            CheeseCollectedToday = 0;
            UpgradesToday.Clear();
            SaveDayStart();
            OnFoodChanged?.Invoke();
            dayOver = false;
        }

        if (DayResultsScreen.Instance != null)
            DayResultsScreen.Instance.Show(results);
    }

    public void PlayerDied()
    {
        if (dayOver) return;
        dayOver = true;

        var results = new DayResults
        {
            day = CurrentDay,
            quota = dailyQuota,
            collected = CheeseCollectedToday,
            quotaMet = false,
            died = true,
            upgrades = new List<string>(UpgradesToday)
        };

        if (DayResultsScreen.Instance != null)
            DayResultsScreen.Instance.Show(results);
    }

    void SaveDayStart()
    {
        savedDay = CurrentDay;
        savedQuota = dailyQuota;
        savedCheese = Cheese;
        savedCoins = Coins;
    }

    public void RestartDay()
    {
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event($"Day {CurrentDay} restarted");
        restoreDayStart = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}