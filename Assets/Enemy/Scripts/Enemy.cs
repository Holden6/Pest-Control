using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Hurtbox hurtbox;
    public Health health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health.healthEmptied.AddListener(onDeath);
        health.healthReduced.AddListener(onDamageTaken);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void onDamageTaken()
    {

    }

    private void onDeath()
    {

    }
}
