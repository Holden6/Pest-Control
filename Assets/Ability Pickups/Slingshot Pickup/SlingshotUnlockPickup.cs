using UnityEngine;
using System;

public class SlingshotUnlockPickup : MonoBehaviour
{
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = GameObject.FindWithTag("Player");
            player.GetComponent<Player>().slingshotUnlocked = true;

            Destroy(gameObject);
        }

    }

}
