using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    public HotbarSlot meleeSlot;
    public HotbarSlot rangedSlot;
    public HotbarSlot bounceSlot;
    public HotbarSlot firecrackerSlot;
    public HotbarSlot healKitSlot;

    PlayerMeleeCombat melee;
    PlayerRangedCombat ranged;

    void Update()
    {
        if (melee == null) melee = FindFirstObjectByType<PlayerMeleeCombat>();
        if (ranged == null) ranged = FindFirstObjectByType<PlayerRangedCombat>();

        var player = Player.instance;
        var inv = PlayerInventory.Instance;

        if (meleeSlot != null && melee != null) meleeSlot.SetActive(melee.meleeActive);
        if (rangedSlot != null)
        {
            bool slingUnlocked = player != null && player.slingshotUnlocked;
            rangedSlot.gameObject.SetActive(slingUnlocked);
            if (slingUnlocked && ranged != null) rangedSlot.SetActive(ranged.rangedActive);
        }

        // Spring: hidden until unlocked, frame = equipped
        if (bounceSlot != null && player != null)
        {
            bounceSlot.gameObject.SetActive(player.springUnlocked);
            bounceSlot.SetActive(player.springActive);
        }

        // Firecrackers: hidden until unlocked, shows the count
        if (firecrackerSlot != null)
        {
            bool unlocked = player != null && player.firecrackersUnlocked;
            firecrackerSlot.gameObject.SetActive(unlocked);
            if (unlocked && inv != null) firecrackerSlot.SetCount(inv.GetCount("Firecracker"));
        }

        // Heal kits
        if (healKitSlot != null && inv != null)
            healKitSlot.SetCount(inv.GetCount("HealKit"));
    }
}