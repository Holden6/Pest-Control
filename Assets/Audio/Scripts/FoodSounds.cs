using UnityEngine;

public class FoodSounds : MonoBehaviour
{
    public AudioClip pickupSound;
    public AudioClip coinSound;

    void OnEnable()
    {
        FoodPickup.OnCollected += PlayPickup;
        CoinPickup.OnCollected += PlayCoin;
    }

    void OnDisable()
    {
        FoodPickup.OnCollected -= PlayPickup;
        CoinPickup.OnCollected -= PlayCoin;
    }

    void PlayPickup(FoodPickup food)
    {
        SoundManager.PlaySound(pickupSound, food.transform.position);
    }

    void PlayCoin(CoinPickup coin)
    {
        SoundManager.PlaySound(coinSound, coin.transform.position);
    }
}