using UnityEngine;

public class MeleeSounds : MonoBehaviour
{
    public AudioClip attackSound;

    PlayerMeleeCombat melee;
    float timeSinceAttack = 0f;

    void Update()
    {
        if (melee == null) melee = FindFirstObjectByType<PlayerMeleeCombat>();
        if (melee == null) return;

        timeSinceAttack += Time.deltaTime;

        if (melee.attackInputAction.action.triggered && melee.meleeActive
            && timeSinceAttack > melee.hitCooldown && !PauseMenu.IsPaused)
        {
            SoundManager.PlaySound(attackSound, melee.transform.position);
            timeSinceAttack = 0f;
        }
    }
}