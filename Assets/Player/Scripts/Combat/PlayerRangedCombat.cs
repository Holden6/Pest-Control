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

    public bool IsCharging => isCharging;
    public float Charge01 => isCharging ? Mathf.Clamp01(chargeTime / maxChargeTime) : 0f;
    public bool IsRangedActive => rangedActive;
    public Animator animator;
    public GameObject slingModel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!this.GetComponent<Player>().slingshotUnlocked)
        {
            return;
        }

        if (rangedToggleInputAction.action.triggered)
        {
            if (this.GetComponent<PlayerMeleeCombat>().meleeActive)
            {
                this.GetComponent<PlayerMeleeCombat>().meleeActive = false;
            }
            rangedActive = !rangedActive;
            
        }

        slingModel.SetActive(rangedActive);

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
        Vector3 spawnPos = transform.position + offset;
        Vector3 direction = firePoint.forward;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Ray centerRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            float skip = Vector3.Distance(cam.transform.position, spawnPos);
            Ray ray = new Ray(centerRay.GetPoint(skip), centerRay.direction);
            Vector3 target = Physics.Raycast(ray, out RaycastHit hit, 200f, ~0, QueryTriggerInteraction.Ignore)
                ? hit.point
                : ray.GetPoint(200f);
            direction = (target - spawnPos).normalized;
        }

        Rigidbody pellet = Instantiate(pelletPrefab, spawnPos, Quaternion.LookRotation(direction));
        pellet.linearVelocity = direction * speed;
        float multiplier = PlayerInventory.Instance != null
            ? PlayerInventory.Instance.DamageMultiplier("RangedDamage")
            : 1f;
        foreach (var hb in pellet.GetComponentsInChildren<Hitbox>())
            hb.damage *= multiplier;


        animator.SetTrigger("RangeFire");
    }
}
