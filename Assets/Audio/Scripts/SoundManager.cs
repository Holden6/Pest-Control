using UnityEngine;

public static class SoundManager
{
    public static void PlaySound(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;

        GameObject soundObject = new GameObject("Sound - " + clip.name);
        soundObject.transform.position = position;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.maxDistance = 25f;
        source.Play();

        Object.Destroy(soundObject, clip.length / pitch);
    }

    static AudioSource uiSource;

    public static void PlayUISound(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        if (uiSource == null)
        {
            GameObject uiObject = new GameObject("UI Sound Source");
            uiSource = uiObject.AddComponent<AudioSource>();
            uiSource.spatialBlend = 0f;
            Object.DontDestroyOnLoad(uiObject);
        }

        uiSource.PlayOneShot(clip, volume);
    }
}