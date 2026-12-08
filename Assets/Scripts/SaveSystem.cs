using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public class SavedCount
{
    public string id;
    public int value;
}

[System.Serializable]
public class SaveData
{
    public string sceneName;
    public int day;
    public int quota;
    public int cheese;
    public int coins;
    public float timeLeft;
    public Vector3 playerPosition;
    public float playerRotationY;
    public string savedAt;
    public int cheeseCollectedToday;
    public int dayStartCheese;
    public int dayStartCoins;
    public float[] spawnWeights;
    public List<SavedCount> itemCounts = new List<SavedCount>();
    public List<SavedCount> upgradeTiers = new List<SavedCount>();
    public List<string> unlockedUpgrades = new List<string>();
    public bool springUnlocked, glideUnlocked, firecrackersUnlocked, slingshotUnlocked;
    public bool[] outpostsDeafeted;
    public bool[] vasesBroken;


}

public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    public static SaveData PendingLoad { get; private set; }

    public static bool HasSave() => File.Exists(SavePath);

    public static void Save(Transform player)
    {
        var fm = FoodManager.Instance;
        var data = new SaveData
        {
            coins = fm.Coins,
            sceneName = SceneManager.GetActiveScene().name,
            day = fm.CurrentDay,
            quota = fm.dailyQuota,
            cheese = fm.Cheese,
            timeLeft = fm.TimeLeft,
            playerPosition = player.position,
            playerRotationY = player.eulerAngles.y,
            savedAt = System.DateTime.Now.ToString("g"),
            cheeseCollectedToday = fm.CheeseCollectedToday,
            dayStartCheese = fm.DayStartCheese,
            dayStartCoins = fm.DayStartCoins,
            spawnWeights = SpawnPoint.GetSaveData(),
            outpostsDeafeted = BasicOutpost.GetSaveData(),
            vasesBroken = Vase.GetSaveData()
        };
        if (PlayerInventory.Instance != null) PlayerInventory.Instance.WriteTo(data);
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        Debug.Log("Game saved to " + SavePath);
    }

    public static SaveData Read()
    {
        if (!HasSave()) return null;
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
    }

    public static void LoadGame()
    {
        var data = Read();
        if (data == null) return;
        PendingLoad = data;
        Time.timeScale = 1f;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(data.sceneName);
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && PendingLoad != null)
        {
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.SetPositionAndRotation(
                PendingLoad.playerPosition,
                Quaternion.Euler(0f, PendingLoad.playerRotationY, 0f));
            if (cc != null) cc.enabled = true;
        }
        SpawnPoint.LoadWeights(PendingLoad.spawnWeights);
        BasicOutpost.LoadData(PendingLoad.outpostsDeafeted);
        Vase.LoadData(PendingLoad.vasesBroken);

        if (PendingLoad != null && PlayerInventory.Instance != null)
            PlayerInventory.Instance.LoadFrom(PendingLoad);
            
        PendingLoad = null;
    }

    public static void DeleteSave()
    {
        if (HasSave()) File.Delete(SavePath);
    }
}