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
        Rigidbody pellet = Instantiate(pelletPrefab, firePoint.position, firePoint.rotation);
        pellet.linearVelocity = firePoint.forward * speed;
    }
}