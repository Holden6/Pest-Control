using UnityEngine;

public class FallSound : MonoBehaviour
{
    public Transform pivot;
    public float fallenAngle = 80f;

    SoundEmitter emitter;
    Quaternion startRotation;
    bool played = false;

    void Start()
    {
        emitter = GetComponent<SoundEmitter>();
        startRotation = pivot.localRotation;
    }

    void Update()
    {
        if (played) return;

        if (Quaternion.Angle(startRotation, pivot.localRotation) >= fallenAngle)
        {
            emitter.Play();
            played = true;
        }
    }
}