using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{

    List<Collider> overlappingColliders = new List<Collider>();
    public float damage = 20f;

    private Hurtbox thisHurtbox = null;

    private void Start()
    {
        thisHurtbox = transform.parent.GetComponentInChildren<Hurtbox>();
    }
    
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
        RemoveNull();
        for (int i = 0; i < overlappingColliders.Count; i++)
        {
            Hurtbox hurtbox = overlappingColliders[i].GetComponent<Hurtbox>();
            if (hurtbox)
            {
                Vector3 knockbackDirection = transform.forward;
                hurtbox.Damage(damage, knockbackDirection);
            }
        }
        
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
