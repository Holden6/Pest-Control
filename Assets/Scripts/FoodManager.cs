using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class FoodManager : MonoBehaviour
{
    public static FoodManager Instance { get; private set; }

    [Header("Day settings")]
    public int dailyQuota = 5;
    public int quotaIncreasePerDay = 1;
    public float dayLengthSeconds = 120f;
    static bool restoreDayStart;
    static int savedDay, savedQuota, savedCheese;
    public int CheeseCollectedToday { get; private set; }
    public List<string> UpgradesToday { get; } = new List<string>();
    bool dayOver;
    

    public int CurrentDay { get; private set; } = 1;
    public int Cheese { get; private set; }
    
    public float TimeLeft { get; private set; }
    public int Surplus => Mathf.Max(0, Cheese - dailyQuota);

    public UnityEvent OnFoodChanged;
    public UnityEvent<bool> OnDayEnded; // true = quota met

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (restoreDayStart)
        {
            CurrentDay = savedDay;
            dailyQuota = savedQuota;
            Cheese = savedCheese;
            restoreDayStart = false;
        }
        else if (SaveSystem.PendingLoad != null)
        {
            var d = SaveSystem.PendingLoad;
            CurrentDay = d.day;
            dailyQuota = d.quota;
            Cheese = d.cheese;
        }
        
        SaveDayStart();
        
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
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f) EndDay();
    }

    public void AddCheese(int amount = 1)
    {
        Cheese += amount;
        CheeseCollectedToday += amount;
        OnFoodChanged?.Invoke();
    }

    public void RecordUpgrade(string upgradeName)
    {
        UpgradesToday.Add(upgradeName);
    }

   public bool TrySpendCheese(int cost)
    {   
        if (cost > Surplus) return false; // can't spend quota cheese
        Cheese -= cost;
        OnFoodChanged?.Invoke();
        return true;
    }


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

    void SaveDayStart()
    {
        savedDay = CurrentDay;
        savedQuota = dailyQuota;
        savedCheese = Cheese;
    }

    public void RestartDay()
    {
        restoreDayStart = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
    
}
