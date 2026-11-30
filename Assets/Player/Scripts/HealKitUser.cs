using UnityEngine;
using UnityEngine.InputSystem;

public class HealKitUser : MonoBehaviour
{
    public float healAmount = 30f;
    public Health health;

    void Start()
    {
        if (health == null) health = GetComponent<Health>();
    }

    void Update()
    {
        if (PauseMenu.IsPaused || DayResultsScreen.IsOpen || InventoryMenu.IsOpen || ShopMenu.IsOpen) return;
        if (Keyboard.current == null || !Keyboard.current.qKey.wasPressedThisFrame) return;
        UseHealKit();
    }

    public bool UseHealKit()
    {
        if (health == null || PlayerInventory.Instance == null) return false;
        if (health.CurrentHealth <= 0f) return false;               // dead: can't heal
        if (health.CurrentHealth >= health.maxHealth) return false; // full: don't waste a kit
        if (!PlayerInventory.Instance.TryUse("HealKit")) return false; // none left

        health.Heal(healAmount);
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Count("Heal kits used");
        return true;
    }
}
