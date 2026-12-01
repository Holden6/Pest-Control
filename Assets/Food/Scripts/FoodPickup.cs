using UnityEngine;
using System;

public class FoodPickup : MonoBehaviour
{
    public static event Action<FoodPickup> OnCollected;
    public SpawnPoint spawnPoint;

    public int value = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Yummy cheese");
            OnCollected?.Invoke(this);
            if (spawnPoint != null)
            {
                spawnPoint.DecWeight();
            }
            Destroy(gameObject);
        }

    }

}
