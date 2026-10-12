using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFirecrackerCombat : MonoBehaviour
{
    [Header("General Settings")]
    public InputActionReference firecrackerInputAction;
    public GameObject firecrackerPrefab;

    [Header("Variable Settings")]
    public float cooldownTotal = 1.0f;
    public Vector3 offset = new Vector3(0f, 2f, 0f);
    public float forwardForce = 2f;
    public float upwardForce = 0.2f;

    private float cooldownCurrent = 1.0f;
    private bool onCooldown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(onCooldown)
        {
            cooldownCurrent += Time.deltaTime;
            if(cooldownCurrent >= cooldownTotal)
            {
                onCooldown = false;
            }
        }

        if (!onCooldown && firecrackerInputAction.action.triggered)
        {
            ThrowFirecracker();
            cooldownCurrent = 0.0f;
            onCooldown = true;
        }
    }

    void ThrowFirecracker()
    {
        GameObject firecracker = Instantiate(firecrackerPrefab, this.transform.position + offset, this.transform.rotation);

        Rigidbody rb = firecracker.GetComponent<Rigidbody>();

        if(rb != null)
        {
            Vector3 forceToApply = this.transform.forward * forwardForce + this.transform.up * upwardForce;
            rb.AddForce(forceToApply, ForceMode.Impulse);
        }
    }
}
