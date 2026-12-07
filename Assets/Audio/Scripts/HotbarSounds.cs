using UnityEngine;

public class HotbarSounds : MonoBehaviour
{
    public AudioClip equipSound;
    public AudioClip unequipSound;

    PlayerMeleeCombat melee;
    PlayerRangedCombat ranged;

    bool lastMelee;
    bool lastRanged;
    bool lastSpring;

    void Update()
    {
        if (melee == null)
        {
            melee = FindFirstObjectByType<PlayerMeleeCombat>();
            if (melee != null) lastMelee = melee.meleeActive;
        }

        if (ranged == null)
        {
            ranged = FindFirstObjectByType<PlayerRangedCombat>();
            if (ranged != null) lastRanged = ranged.rangedActive;
        }

        if (melee != null && melee.meleeActive != lastMelee)
        {
            lastMelee = melee.meleeActive;
            PlayEquipSound(lastMelee);
        }

        if (ranged != null && ranged.rangedActive != lastRanged)
        {
            lastRanged = ranged.rangedActive;
            PlayEquipSound(lastRanged);
        }

        if (Player.instance != null && Player.instance.springActive != lastSpring)
        {
            lastSpring = Player.instance.springActive;
            PlayEquipSound(lastSpring);
        }
    }

    void PlayEquipSound(bool equipped)
    {
        if (equipped) SoundManager.PlayUISound(equipSound);
        else SoundManager.PlayUISound(unequipSound);
    }
}