using UnityEngine;
using UnityEngine.UI;

public class SpringChargeUI : MonoBehaviour
{
    public Image chargeBar;
    public float minMultiplier = 1f;

    void Update()
    {
        var p = Player.instance;

        bool charging = p != null && p.springUnlocked && p.springActive && p.isGrounded
                        && p.springChargeAction != null && p.springChargeAction.action.IsPressed();

        bool show = charging && !PauseMenu.IsPaused && !DayResultsScreen.IsOpen
                    && !InventoryMenu.IsOpen && !MapMenu.IsOpen && !DialogueBox.IsOpen;

        chargeBar.gameObject.SetActive(show);
        if (show)
            chargeBar.fillAmount = Mathf.InverseLerp(minMultiplier, p.springMultiplierMax, p.springMultiplier);
    }
}