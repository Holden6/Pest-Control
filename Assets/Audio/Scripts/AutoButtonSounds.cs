using UnityEngine;
using UnityEngine.UI;

public class AutoButtonSounds : MonoBehaviour
{
    public AudioClip hoverSound;
    public AudioClip clickSound;

    void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if (button.GetComponent<ButtonSounds>() != null) continue;

            ButtonSounds sounds = button.gameObject.AddComponent<ButtonSounds>();
            sounds.hoverSound = hoverSound;
            sounds.clickSound = clickSound;
        }
    }
}
