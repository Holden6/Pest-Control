using UnityEngine;
using System;

public class GlideUnlockPickup : MonoBehaviour
{
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = GameObject.FindWithTag("Player");
            player.GetComponent<Player>().glideUnlocked = true;

            Destroy(gameObject);
        }

    }

}