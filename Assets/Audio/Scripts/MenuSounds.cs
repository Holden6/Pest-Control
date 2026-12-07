using UnityEngine;

public class MenuSounds : MonoBehaviour
{
    public AudioClip openSound;
    public AudioClip closeSound;

    bool wasPaused;
    bool wasInventory;
    bool wasMap;
    bool wasShop;

    void Update()
    {
        if (PauseMenu.IsPaused != wasPaused)
        {
            wasPaused = PauseMenu.IsPaused;
            PlayMenuSound(wasPaused);
        }

        if (InventoryMenu.IsOpen != wasInventory)
        {
            wasInventory = InventoryMenu.IsOpen;
            PlayMenuSound(wasInventory);
        }

        if (MapMenu.IsOpen != wasMap)
        {
            wasMap = MapMenu.IsOpen;
            PlayMenuSound(wasMap);
        }

        if (ShopMenu.IsOpen != wasShop)
        {
            wasShop = ShopMenu.IsOpen;
            PlayMenuSound(wasShop);
        }
    }

    void PlayMenuSound(bool opened)
    {
        if (opened) SoundManager.PlayUISound(openSound);
        else SoundManager.PlayUISound(closeSound);
    }
}
