using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public Health health;        // health script to display
    public RectTransform fill;   // the health fill bar

    void Start()
    {
        if (health == null)   // if nothing is assigned in the Inspector
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null) health = player.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (health == null) return;  //if the player was destroyed 

        Vector2 max = fill.anchorMax;
        max.x = health.HealthPercent;  
        fill.anchorMax = max;
    }
}
