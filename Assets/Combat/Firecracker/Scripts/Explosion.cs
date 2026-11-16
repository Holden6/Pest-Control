using UnityEngine;
using static CombatBox;

public class Explosion : MonoBehaviour
{
    public Hitbox hitbox;
    public float explosionDuration = 1.0f;
    public CombatBox.BelongingType belongingType;
    public ParticleSystem fireParticles;
    public ParticleSystem smokeParticles;
    private bool damaged = false;
    public float damage;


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
                hurtbox.Damage(damage, knockbackDirection);
                fireParticles.Play();
                smokeParticles.Play();
            }

            damaged = true;
            Destroy(gameObject, explosionDuration);
        }
        
    }

}
