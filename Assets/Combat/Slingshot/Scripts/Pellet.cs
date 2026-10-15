using UnityEngine;

public class Pellet : MonoBehaviour
{
    public float damage = 15f;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void OnCollisionEnter(Collision collision)
    {
        Hurtbox hurtbox = collision.collider.GetComponentInChildren<Hurtbox>();

        if (hurtbox != null)
        {
            hurtbox.Damage(damage);
        }

        Destroy(gameObject);
    }
}
