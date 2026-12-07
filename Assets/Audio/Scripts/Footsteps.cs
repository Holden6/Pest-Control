using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public float stepDistance = 0.5f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundRadius = 0.3f;

    SoundEmitter emitter;
    Vector3 lastPosition;
    float distanceMoved = 0f;

    void Start()
    {
        emitter = GetComponent<SoundEmitter>();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (groundCheck != null && !Physics.CheckSphere(groundCheck.position, groundRadius, groundLayer))
        {
            lastPosition = transform.position;
            return;
        }

        Vector3 move = transform.position - lastPosition;
        move.y = 0f;

        distanceMoved += move.magnitude;
        lastPosition = transform.position;

        if (distanceMoved >= stepDistance)
        {
            emitter.Play();
            distanceMoved = 0f;
        }
    }
}