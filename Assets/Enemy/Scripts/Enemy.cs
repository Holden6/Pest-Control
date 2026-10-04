using UnityEngine;

public class Enemy : MonoBehaviour
{
    public CharacterController characterController;
    public Animator animator;
    public ParticleSystem particles;
    public Health health;
    public Hurtbox hurtbox;
    public Transform groundCheck;
    public LayerMask groundMask;
    public float groundDistance = 0.4f;
    public bool isGrounded;
    public float gravity = -9.81f;
    public float knockbackForce = 1f;
    public float knockbackHeight = 1f;
    public float groundDrag = 5f;

    private Vector3 velocity = Vector3.zero;
    private bool isDead = false;

    void Start()
    {
        health.healthEmptied.AddListener(onDeath);
        health.healthReduced.AddListener(onDamageTaken);
        hurtbox.knockedback.AddListener(ApplyKnockback);
    }

    void Update()
    {
        if (isDead) return;
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else if (isGrounded && velocity.y < 0)
        {
            velocity.y = -5f;
            Vector3 targetVelocity = new Vector3(0, -5, 0);
            velocity = Vector3.Lerp(velocity, targetVelocity, Time.deltaTime * groundDrag);
            print(velocity);
        }

        characterController.Move(velocity * Time.deltaTime);
    }

    private void onDamageTaken()
    {
        if (isDead) return;
        animator.Play("EnemyDamaged", -1, 0.0f);
        particles.Play();
    }

    private void onDeath()
    {
        if (isDead) return;
        animator.Play("EnemyDeath", -1, 0.0f);
        particles.Play();
        isDead = true;
        characterController.enabled = false;
        Destroy(gameObject, 1f);
    }

    private void ApplyKnockback(Vector3 knockbackDirection)
    {
        if (isDead) return;
        knockbackDirection.y = 0f;

        if (isGrounded)
        {
            velocity.y = 0f;
            velocity += (knockbackDirection.normalized * knockbackForce) + (Vector3.up * Mathf.Sqrt(knockbackHeight * -2f * gravity));
        }
        else
        {
            velocity.y = 0f;
            velocity += (knockbackDirection.normalized * knockbackForce);
        }
    }
}
