using UnityEngine;

public class CreditsMenu : MonoBehaviour
{
    public GameObject creditsPanel;

    void Start()
    {
        creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false);
    }
}
