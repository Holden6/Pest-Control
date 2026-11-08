using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    public Image crosshair;
    public Image chargeBar;
    public Color idleColor = Color.white;
    public Color chargedColor = new Color(1f, 0.8f, 0.2f);

    PlayerRangedCombat ranged;

    void Update()
    {
        if (ranged == null) ranged = FindFirstObjectByType<PlayerRangedCombat>();

        bool show = ranged != null && ranged.IsRangedActive
                    && !PauseMenu.IsPaused && !DayResultsScreen.IsOpen;
        float charge = ranged != null ? ranged.Charge01 : 0f;

        crosshair.gameObject.SetActive(show);
        crosshair.color = Color.Lerp(idleColor, chargedColor, charge);

        if (chargeBar != null)
        {
            chargeBar.gameObject.SetActive(show && ranged.IsCharging);
            chargeBar.fillAmount = charge;
        }
    }
}