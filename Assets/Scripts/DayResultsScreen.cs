using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DayResults
{
    public int day, quota, collected, spare;
    public bool quotaMet;
    public List<string> upgrades;
    public bool died;
    public int coinsEarned;
}

public class DayResultsScreen : MonoBehaviour
{
    public static DayResultsScreen Instance { get; private set; }
    public static bool IsOpen { get; private set; }

    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text statsText;
    public TMP_Text upgradesText;
    public GameObject nextDayButton;
    public GameObject retryButton;
    public string mainMenuScene = "Start_Menu_UI";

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

    public void Show(DayResults r)
    {
        IsOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) playerLook.enabled = false;

        if (r.died) titleText.text = $"You died on day {r.day}";
        else titleText.text = r.quotaMet ? $"Day {r.day} complete!" : $"Day {r.day} failed";

        statsText.text = $"Cheese collected: {r.collected}\n" +
                         $"Quota: {r.quota} ({(r.quotaMet ? "met" : "missed")})";
        if (r.quotaMet) statsText.text += $"\nSpare cheese: {r.spare}  (sold for {r.coinsEarned} coins)";

        upgradesText.text = r.upgrades.Count > 0
            ? "Upgrades gained:\n" + string.Join("\n", r.upgrades)
            : "No new upgrades today";

        nextDayButton.SetActive(r.quotaMet);
        retryButton.SetActive(!r.quotaMet);
    }

    public void NextDay()
    {
        IsOpen = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null) playerLook.enabled = true;
    }

    public void RetryDay()
    {
        IsOpen = false;
        FoodManager.Instance.RestartDay();
    }

    public void MainMenu()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
