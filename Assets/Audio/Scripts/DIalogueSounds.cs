using UnityEngine;

using UnityEngine;

public class DialogueSounds : MonoBehaviour
{
    public AudioClip blipSound;
    public int charsPerBlip = 2;
    public float volume = 0.5f;

    int lastCount = 0;

    void Update()
    {
        if (DialogueBox.Instance == null || !DialogueBox.IsOpen)
        {
            lastCount = 0;
            return;
        }

        int count = DialogueBox.Instance.bodyText.maxVisibleCharacters;

        if (count == int.MaxValue) return;
        if (count < lastCount) lastCount = 0;

        if (count - lastCount >= charsPerBlip)
        {
            SoundManager.PlayUISound(blipSound, volume);
            lastCount = count;
        }
    }
}
