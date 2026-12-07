using UnityEngine;

public class ImpactSound : MonoBehaviour
{
    public float minImpactSpeed = 1f;

    SoundEmitter emitter;

    void Start()
    {
        emitter = GetComponent<SoundEmitter>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude >= minImpactSpeed)
        {
            emitter.Play();
        }
    }
}