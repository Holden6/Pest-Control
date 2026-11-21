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

        if (meleeSlot != null && melee != null) meleeSlot.SetActive(melee.meleeActive);
        if (rangedSlot != null && ranged != null) rangedSlot.SetActive(ranged.rangedActive);

        if (firecrackerSlot != null && PlayerInventory.Instance != null)
            firecrackerSlot.SetCount(PlayerInventory.Instance.GetCount("Firecracker"));

        var player = Player.instance;
        if (bounceSlot != null && player != null)
        {       
            bounceSlot.gameObject.SetActive(player.springUnlocked); // hide until unlocked
            bounceSlot.SetActive(player.springActive);              // frame = equipped
        }

        if (healKitSlot != null && PlayerInventory.Instance != null)
            healKitSlot.SetCount(PlayerInventory.Instance.GetCount("HealKit"));
    }
}