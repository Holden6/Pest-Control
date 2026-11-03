using UnityEngine;

public class Pellet : MonoBehaviour
{
    public float damage = 15f;
    public Hitbox hitbox;
    /*
    private void OnTriggerEnter(Collider other)
    {
        Hurtbox hurtbox = other.GetComponent<Hurtbox>();

        if (hurtbox != null)
        {
            hurtbox.Damage(damage);
        }

        Destroy(gameObject);
    }
    */
    void Start()
    {
        Destroy(gameObject, 5f);
    }
    private void Update()
    {
        if (hitbox.HitOverlapping())
        {
            Destroy(gameObject);
        }
    }
}
