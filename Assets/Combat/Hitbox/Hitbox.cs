using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public string targetTag;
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
        RemoveNull();
        for (int i = 0; i < overlappingColliders.Count; i++)
        {
            Hurtbox hurtbox = overlappingColliders[i].GetComponent<Hurtbox>();
            if (hurtbox == null) continue;
            if (hurtbox.transform.parent == null) continue;
            if (!hurtbox.transform.parent.CompareTag(targetTag)) continue;
            
            Vector3 knockbackDirection = transform.forward;
            print("Hurtbox == null: " + (hurtbox == null));
            print("health: " + hurtbox.health);
            hurtbox.Damage(damage, knockbackDirection);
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
