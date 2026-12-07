 using UnityEngine;

public class Firecracker : MonoBehaviour
{
    [Header("Explosion Prefab")]
    public GameObject explosionPrefab;

    [Header("Explosion Settings")]
    public float fuseDuration = 5.0f;

    private bool hasDetonated = false;
    private float countdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdown = fuseDuration;
    }

    // Update is called once per frame
    void Update()
    {
        //decrement timer until explode
        countdown -= Time.deltaTime;

        if (countdown <= 0f && !hasDetonated)
        {
            Detonate();
            if (hasDetonated)
            {
                //Debug.Log("Firecracker detonated - destroying object");
                Destroy(gameObject);
            }
        }
    }

    public void Detonate()
    {
        //Debug.Log("Fuse expired - Detonating Firecracker object");

        if (explosionPrefab != null)
        {
            //calculate blast radius and damage
            GameObject explosion = Instantiate(explosionPrefab);
            float multiplier = PlayerInventory.Instance != null
                ? PlayerInventory.Instance.DamageMultiplier("FirecrackerDamage")
                : 1f;
            var blast = explosion.GetComponent<Explosion>();
            if (blast != null) blast.damage *= multiplier;
            explosion.transform.position = transform.position;
            Physics.SyncTransforms();
            hasDetonated = true;
        }
    }
}
