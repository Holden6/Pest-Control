using UnityEngine;

public class FoodSounds : MonoBehaviour
{
    public AudioClip pickupSound;

    void OnEnable()
    {
        FoodPickup.OnCollected += PlayPickup;
    }

    void OnDisable()
    {
        FoodPickup.OnCollected -= PlayPickup;
    }

    void PlayPickup(FoodPickup food)
    {
        SoundManager.PlaySound(pickupSound, food.transform.position);
    }
}
