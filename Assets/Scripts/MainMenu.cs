using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "GameScene";
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }
    public void NewGame()
    {
        WorldFlags.ClearAll();
        IntroCutscene.PlayOnNextLoad = true;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    
}
