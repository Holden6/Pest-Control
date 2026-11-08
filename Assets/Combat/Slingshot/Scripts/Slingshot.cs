using UnityEngine;
using UnityEngine.InputSystem;

public class Slingshot : MonoBehaviour
{
    public Rigidbody pelletPrefab;
    public Transform firePoint;
    public float minSpeed = 10f;
    public float maxSpeed = 35f;
    public float maxChargeTime = 1f;

    private float chargeTime;
    private bool isCharging;
    public bool IsCharging => isCharging;
    public float Charge01 => isCharging ? Mathf.Clamp01(chargeTime / maxChargeTime) : 0f;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        // Start pulling back
        if (mouse.rightButton.wasPressedThisFrame)
        {
            isCharging = true;
            chargeTime = 0f;
        }

        if (isCharging)
        {
            chargeTime += Time.deltaTime;

            // Let go to fire
            if (mouse.rightButton.wasReleasedThisFrame)
            {
                float charge = Mathf.Clamp01(chargeTime / maxChargeTime);
                float speed = Mathf.Lerp(minSpeed, maxSpeed, charge);
                Fire(speed);
                isCharging = false;
            }
        }
    }

    void Fire(float speed)
    {
        //Pellets aim at crosshair
        Vector3 direction = firePoint.forward;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Ray centerRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            float skip = Vector3.Distance(cam.transform.position, firePoint.position);
            Ray ray = new Ray(centerRay.GetPoint(skip), centerRay.direction);
            Vector3 target = Physics.Raycast(ray, out RaycastHit hit, 200f) ? hit.point : ray.GetPoint(200f);
            direction = (target - firePoint.position).normalized;
        }

        Rigidbody pellet = Instantiate(pelletPrefab, firePoint.position, Quaternion.LookRotation(direction));
        pellet.linearVelocity = direction * speed;
    }
}