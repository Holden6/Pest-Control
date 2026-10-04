using UnityEngine;

public class PlayerCameraCollision : MonoBehaviour
{
    [Header("Settings")]
    public float distance = 8f;
    public float sphereCastRadius = 1f;
    public float smoothing = 10f;
    public LayerMask groundLayer;

    [Header("Components")]
    public Transform cameraAnchor;
    public Transform cam;

    float currentDistance;


    void Update()
    {
        RaycastHit hit;
        float targetDistance;
        if (Physics.SphereCast(cameraAnchor.position, sphereCastRadius, -cameraAnchor.forward, out hit, distance, groundLayer))
            targetDistance = (hit.point - cameraAnchor.position).magnitude - sphereCastRadius;
        else
            targetDistance = distance;

        if (targetDistance > 0)
        {
            currentDistance = Mathf.Lerp(currentDistance, targetDistance, smoothing * Time.deltaTime);

            Vector3 targetPoint = cameraAnchor.position - cameraAnchor.forward * currentDistance;
            cam.position = targetPoint;
        }
        cam.LookAt(cameraAnchor.position);
    }
}
