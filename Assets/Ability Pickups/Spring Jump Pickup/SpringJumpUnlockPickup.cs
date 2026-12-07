using UnityEngine;
using System;

public class SpringJumpUnlockPickup : MonoBehaviour
{
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = GameObject.FindWithTag("Player");
            player.GetComponent<Player>().springUnlocked = true;

            Destroy(gameObject);
        }

    }

}