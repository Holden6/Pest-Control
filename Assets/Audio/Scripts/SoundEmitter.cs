using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public AudioClip[] clips;
    public float volume = 1f;
    public float minPitch = 1f;
    public float maxPitch = 1f;
    public bool playOnce = false;

    bool hasPlayed = false;

    public void Play()
    {
        if (clips.Length == 0) return;
        if (playOnce && hasPlayed) return;
        hasPlayed = true;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        float pitch = Random.Range(minPitch, maxPitch);
        SoundManager.PlaySound(clip, transform.position, volume, pitch);
    }
}
