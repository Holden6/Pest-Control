using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public float damage = 20f;
    public void OnTriggerEnter(Collider other)
    {
        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox)
        {
            hurtbox.health.Damage(damage);
        }
    }
}
