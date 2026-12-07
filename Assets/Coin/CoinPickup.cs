using UnityEngine;
using System;

public class CoinPickup : MonoBehaviour
{
    public static event Action<CoinPickup> OnCollected;

    public int value = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Not so yummy coin?");
            OnCollected?.Invoke(this);

            var fm = FoodManager.Instance;
            fm.AddCoins(value);

            Destroy(gameObject);
        }

    }

}