using UnityEngine;

public class Enemy : MonoBehaviour
{
    public CharacterController characterController;
    public Animator animator;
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
        animator.Play("EnemyDamaged", -1, 0.0f);
    }

    private void onDeath()
    {
        Destroy(gameObject);
    }
}
