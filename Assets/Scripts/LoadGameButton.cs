using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadGameButton : MonoBehaviour
{
    public Button loadButton;
    public TMP_Text infoText;

    void Start()
    {
        var data = SaveSystem.Read();
        loadButton.interactable = data != null;
        if (infoText != null)
            infoText.text = data != null ? $"Day {data.day}, saved {data.savedAt}" : "";
    }

    public void Load()
    {
        SaveSystem.LoadGame();
    }
}