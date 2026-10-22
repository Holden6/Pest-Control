using UnityEngine;
using UnityEngine.AI;

public class RatEnemy : MonoBehaviour
{
    public float gravity = -30.0f;
    public float knockbackHeight = 2f;
    public float knockbackSpeed = 5f;
    public float attackRange = 2f;
    public Hurtbox hurtbox;
    public Hitbox hitbox;
    public GroundCheck groundCheck;
    private NavMeshAgent agent;
    private Rigidbody rb;
    private bool isGrounded;
    private bool rbActive;
    private bool inAttackRange;
    void Awake()
    {
        // Find Components
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        // Connect Events
        hurtbox.hitFromDirection.AddListener(HitFromDirection);
    }

    void Update()
    {
        UpdateAttack();

        isGrounded = groundCheck.GetIsGrounded();
        if (!rbActive)
        {
            agent.SetDestination(Player.instance.transform.position);
        }
        
        if (!agent.enabled && isGrounded)
        {
            print("Landed");
            SetRigidbodyActive(false);
        }
        
    }

    void UpdateAttack()
    {
        bool updatedInAttackRange = (Player.instance.transform.position - transform.position).magnitude < attackRange;
        if (!inAttackRange && updatedInAttackRange)
        {
            inAttackRange = updatedInAttackRange;
            if (!rbActive)
            {
                print("Attacking");
                hitbox.HitOverlapping();
            }
        }
        else if (inAttackRange && !updatedInAttackRange)
        {
            inAttackRange = updatedInAttackRange;
        }
    }

    private void FixedUpdate()
    {
        if (!rb.isKinematic)
        {
            rb.AddForce(new Vector3(0, gravity, 0), ForceMode.Acceleration);
        }
    }

    void HitFromDirection(Vector3 direction)
    {
        print("Hit");
        SetRigidbodyActive(true);
        ApplyKnockBack(direction);
    }

    void SetRigidbodyActive(bool active)
    {
        rbActive = active;
        agent.enabled = !active;
        rb.isKinematic = !active;
    }

    public void ApplyKnockBack(Vector3 knockbackDirection)
    {
        print("Knocking");
        Vector3 velocity = new Vector3(knockbackDirection.x, 0, knockbackDirection.z).normalized * knockbackSpeed;
        if (isGrounded)
        {
            velocity.y = Mathf.Sqrt(knockbackHeight * -2f * gravity);
            rb.AddForce(velocity, ForceMode.VelocityChange);
        }
        else
        {
            velocity.y = 0;
            rb.AddForce(velocity * 2f, ForceMode.Impulse);
        }
    }
}
