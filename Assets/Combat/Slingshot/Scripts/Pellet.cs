using UnityEngine;

public class Pellet : MonoBehaviour
{
    public float damage = 15f;
    public Hitbox hitbox;
    public AudioClip fireSound;
    public AudioClip hitSound;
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
        SoundManager.PlaySound(fireSound, transform.position);
        Destroy(gameObject, 5f);
    }
    private void Update()
    {
        if (hitbox.HitOverlapping())
        {
            SoundManager.PlaySound(hitSound, transform.position, 0.7f);
            Destroy(gameObject);
        }
    }

  

}
