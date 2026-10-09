using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent healthEmptied;
    public UnityEvent healthReduced;
    public UnityEvent healthIncreased;
    public UnityEvent healthFilled;
    public float maxHealth = 100;
    public float startingHealth = 100;
    private float currentHealth;
    public float CurrentHealth => currentHealth;
    public float HealthPercent => currentHealth/maxHealth;

    void Start()
    {
        currentHealth = startingHealth;
    }

    public void Damage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            healthEmptied.Invoke();
        }
        else
        {
            healthReduced.Invoke();
        }
        print("Health = " + currentHealth);
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            healthFilled.Invoke();
        }
        else
        {
            healthIncreased.Invoke();
        }
    }
}
