using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [System.NonSerialized]
    public UnityEvent healthEmptied;
    [System.NonSerialized]
    public UnityEvent healthReduced;
    [System.NonSerialized]
    public UnityEvent healthIncreased;
    [System.NonSerialized]
    public UnityEvent healthFilled;
    public float maxHealth = 100;
    public float startingHealth = 100;
    private float currentHealth;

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
