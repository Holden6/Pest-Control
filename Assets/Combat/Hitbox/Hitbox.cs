using System.Collections.Generic;
using UnityEngine;

public class Hitbox : CombatBox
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

    public bool HitOverlapping()
    {
        RemoveNull();
        for (int i = 0; i < overlappingColliders.Count; i++)
        {
            Hurtbox hurtbox = overlappingColliders[i].GetComponent<Hurtbox>();
            if (hurtbox == null) continue;
            if (hurtbox.belongingType == belongingType) continue;
            
            Vector3 knockbackDirection = transform.forward;
            hurtbox.Damage(damage, knockbackDirection);
            return true;
            
        }
        return false;
        
    }

    private void RemoveNull()
    {
        bool hasNull = false;
        for (int i = 0; i < overlappingColliders.Count; i++)
        {
            if (!overlappingColliders[i])
            {
                hasNull = true;
                overlappingColliders.RemoveAt(i);
                break;
            }
        }

        if (hasNull)
        {
            RemoveNull();
        }
    }
}
