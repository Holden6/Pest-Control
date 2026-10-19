using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRangedCombat : MonoBehaviour
{
    [Header("General Settings")]
    public InputActionReference attackInputAction;
    public InputActionReference rangedToggleInputAction;
    public Rigidbody pelletPrefab;
    public Transform firePoint; //Can be adjusted to fix trajectory
    public Vector3 offset = new Vector3(0f, 1.5f, 0f); //Remove once trajectory fixed

    [Header("Variable Settings")]
    public float cooldownTotal = 0.2f;
    public bool rangedActive = false;
    public float minSpeed = 10f;
    public float maxSpeed = 35f;
    public float maxChargeTime = 1f;

    private float chargeTime;
    private bool isCharging;
    private float cooldownCurrent = 0.2f;
    private bool onCooldown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (rangedToggleInputAction.action.triggered)
        {
            if (this.GetComponent<PlayerMeleeCombat>().meleeActive)
            {
                this.GetComponent<PlayerMeleeCombat>().meleeActive = false;
            }
            rangedActive = !rangedActive;
        }

        if (onCooldown)
        {
            cooldownCurrent += Time.deltaTime;
            if (cooldownCurrent >= cooldownTotal)
            {
                onCooldown = false;
            }
        }

        // Start pulling back
        if (!onCooldown && rangedActive && attackInputAction.action.WasPressedThisFrame())
        {
            isCharging = true;
            chargeTime = 0f;
        }

        if (!onCooldown && rangedActive && isCharging)
        {
            chargeTime += Time.deltaTime;

            // Let go to fire
            if (attackInputAction.action.WasReleasedThisFrame())
            {
                float charge = Mathf.Clamp01(chargeTime / maxChargeTime);
                float speed = Mathf.Lerp(minSpeed, maxSpeed, charge);
                Fire(speed);
                isCharging = false;
                cooldownCurrent = 0.0f;
                onCooldown = true;
            }
        }
    }
    void Fire(float speed)
    {
        //Need to change so trajectory depends on camera orientation, but works for now
        Rigidbody pellet = Instantiate(pelletPrefab, firePoint.position + offset, firePoint.rotation);
        pellet.linearVelocity = firePoint.forward * speed;
    }
}
