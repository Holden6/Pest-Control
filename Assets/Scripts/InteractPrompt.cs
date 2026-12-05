using TMPro;
using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
    public static InteractPrompt Instance { get; private set; }

    public GameObject panel;
    public TMP_Text text;

    object owner;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(object who, string message)
    {
        owner = who;
        text.text = message;
        if (!panel.activeSelf) panel.SetActive(true);
    }

    public void Hide(object who)
    {
        if (owner != who) return;
        owner = null;
        panel.SetActive(false);
    }
}