using UnityEngine;
using static CombatBox;

public class Explosion : MonoBehaviour
{
    public ParticleSystem particles;
    public Hitbox hitbox;
    public float explosionDuration = 1.0f;
    public CombatBox.BelongingType belongingType;
    private bool damaged = false;
    public float damage;

    private void Start()
    {
        particles.Play();
    }
    void Update()
    {
        if(!damaged)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 7f);
            for (int i = 0; i < hitColliders.Length; i++)
            {
                Hurtbox hurtbox = hitColliders[i].GetComponent<Hurtbox>();
                if (hurtbox == null) continue;
                if (hurtbox.belongingType == belongingType) continue;
                Vector3 knockbackDirection = transform.forward;
                hurtbox.Damage(damage, knockbackDirection, 0);
            }

            damaged = true;
            Destroy(gameObject, explosionDuration);
        }
        
    }

}
