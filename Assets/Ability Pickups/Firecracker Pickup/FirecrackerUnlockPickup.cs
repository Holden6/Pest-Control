using UnityEngine;
using System;

public class FirecrackerUnlockPickup : MonoBehaviour
{
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = GameObject.FindWithTag("Player");
            player.GetComponent<Player>().firecrackersUnlocked = true;

            Destroy(gameObject);
        }

    }

}