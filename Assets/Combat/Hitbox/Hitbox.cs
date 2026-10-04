using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{

    List<Collider> overlappingColliders = new List<Collider>();
    public float damage = 20f;
    private void OnTriggerEnter(Collider other)
    {
        if (!overlappingColliders.Contains(other))
        {
            overlappingColliders.Add(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (overlappingColliders.Contains(other))
        {
            overlappingColliders.Remove(other);
        }
    }

    public void HitOverlapping()
    {
        for (int i = 0; i < overlappingColliders.Count; i++)
        {
            Hurtbox hurtbox = overlappingColliders[i].GetComponent<Hurtbox>();
            if (hurtbox)
            {
                hurtbox.health.Damage(damage);
            }
        }
        
    }
}
