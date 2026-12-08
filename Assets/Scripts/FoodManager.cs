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
    public bool DayActive { get; private set; }
    public bool InHome { get; private set; }
    public string CurrentRoom { get; private set; } = "";
    bool readyForNewDay = true;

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

    [Header("Home")]
    public Transform homeSpawn;
    public GameObject day1Book;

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

        if(CurrentDay == 1)
        {
            day1Book.SetActive(true);
        }
       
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

        var zone = UpdateRoom();
        bool inDayRoom = zone != null && zone.dayTimerRuns;

        if (!DayActive)
        {
            if (InHome) readyForNewDay = true;
            if (inDayRoom && readyForNewDay) StartDay();
            return;
        }

        if (InHome)            // came back home: the day is over
        {
            EndDay();
            return;
        }

        TimeLeft -= Time.deltaTime;

        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            TeleportHome();   // back to the attic first
            EndDay();         // then the results screen
        }
    }

    RoomZone UpdateRoom()
    {   
        var player = Player.instance;
        if (player == null) return null;

        var zone = RoomZone.At(player.transform.position);
        if (zone != null) InHome = !zone.dayTimerRuns;   // between zones: keep the last state

        string room = zone != null ? zone.roomName : CurrentRoom;
        if (room != CurrentRoom)
        {
            CurrentRoom = room;
            if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Entered " + room);
        }   
        return zone;
    }   

    void StartDay()
    {
        DayActive = true;
        readyForNewDay = false;
        TimeLeft = dayLengthSeconds;
        SaveDayStart();                 // "Try Again" restores the cheese and coins from this moment
        OnFoodChanged?.Invoke();
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event($"Day {CurrentDay} started");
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
        if (dayOver || !DayActive) return;
        dayOver = true;
        DayActive = false;

        if (day1Book.activeSelf)
        {
            day1Book.SetActive(false);
        }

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

    public void TeleportHome()
    {
        var player = Player.instance;
        if (player == null || homeSpawn == null) return;

        // The CharacterController would snap the player back, so switch it off while moving
        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.SetPositionAndRotation(homeSpawn.position + Vector3.up * 1f, homeSpawn.rotation);
        if (cc != null) cc.enabled = true;
        Physics.SyncTransforms();

        InHome = true;
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Teleported home (End Day)");
    }

    public void PlayerDied()
    {
        if (dayOver) return;
        dayOver = true;
        DayActive = false;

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
        if (PlayerInventory.Instance != null) PlayerInventory.Instance.SaveDayStart();
    }

    public void RestartDay()
    {
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event($"Day {CurrentDay} restarted");
        restoreDayStart = true;
        Time.timeScale = 1f;
        PlayerInventory.RequestRestore();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}