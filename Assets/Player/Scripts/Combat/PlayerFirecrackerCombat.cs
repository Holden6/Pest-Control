using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFirecrackerCombat : MonoBehaviour
{
    public InputActionReference firecrackerInputAction;
    public GameObject firecrackerPrefab;
    public Vector3 offset = new Vector3(0f, 2f, 0f);
    public float forwardForce = 2f;
    public float upwardForce = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (firecrackerInputAction.action.triggered)
        {
            ThrowFirecracker();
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
