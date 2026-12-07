using UnityEngine;

public class SlingshotSounds : MonoBehaviour
{
    public AudioClip pullSound;

    PlayerRangedCombat ranged;
    bool wasCharging = false;

    void Update()
    {
        if (ranged == null) ranged = FindFirstObjectByType<PlayerRangedCombat>();
        if (ranged == null) return;

        if (ranged.IsCharging && !wasCharging && !PauseMenu.IsPaused)
        {
            SoundManager.PlaySound(pullSound, ranged.transform.position);
        }

        wasCharging = ranged.IsCharging;
    }
}