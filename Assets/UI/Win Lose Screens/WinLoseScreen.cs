using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseScreen : MonoBehaviour
{
    public string SceneToTransferTo = "Start_Menu_UI";
    public static WinLoseScreen instance;
    public GameObject WinPanel;
    public GameObject LosePanel;
    public GameObject DeathPanel;
    private float timeSinceOver = 0f;
    private bool isOver = false;

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
        DeathPanel.SetActive(false);
        timeSinceOver = 0f;
    }

    private void Update()
    {
        if (isOver)
        {
            timeSinceOver += Time.deltaTime;
            if (timeSinceOver > 3f)
            {
                isOver = false;
                if (DeathPanel.activeSelf && FoodManager.Instance != null)
                {
                    DeathPanel.SetActive(false);
                    FoodManager.Instance.PlayerDied();
                }
                else
                {
                    SceneManager.LoadScene(SceneToTransferTo);
                }
                return;
            }
        }
    }

    public void Lose()
    {
        isOver = true;
        LosePanel.SetActive(true);
    }

    public void Win()
    {
        isOver = true;
        WinPanel.SetActive(true);
    }

    public void Die()
    {
        isOver = true;
        DeathPanel.SetActive(true);
    }
}
