using TMPro;
using UnityEngine;

public class FoodUI : MonoBehaviour
{
    public TMP_Text cheeseText;
    public TMP_Text dayText;
    public TMP_Text timerText;
    public TMP_Text coinsText;

    void Start()
    {
        FoodManager.Instance.OnFoodChanged.AddListener(Refresh);
        Refresh();
    }

    void OnDestroy()
    {
        if (FoodManager.Instance != null)
            FoodManager.Instance.OnFoodChanged.RemoveListener(Refresh);
    }

    void Update()
    {
        int t = Mathf.CeilToInt(Mathf.Max(0, FoodManager.Instance.TimeLeft));
        var fm = FoodManager.Instance;
        string time = $"{t / 60}:{t % 60:00}";
        timerText.text = fm.TimerRunning ? time : $"{time} (paused)";
    }

    void Refresh()
    {
        var fm = FoodManager.Instance;
        cheeseText.text = $"Cheese: {fm.Cheese} / {fm.dailyQuota}  (spare: {fm.Surplus})";
        dayText.text = $"Day {fm.CurrentDay}";
        if (coinsText != null) coinsText.text = $"Coins: {fm.Coins}";
    }
}

