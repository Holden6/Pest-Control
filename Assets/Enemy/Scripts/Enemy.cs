using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public GameObject avatar; 
    public GameObject healthUI;
    public Hurtbox hurtbox;
    public Health health;
    public NavMeshAgent navAgent;
    public Rigidbody rb;
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    public float gravity = -30f;

    public bool isGrounded;
    public ParticleSystem particles;

    #region State Machine 
    public EnemyStateMachine StateMachine { get; set; }
    public EnemyIdle IdleState { get; set; }
    public EnemyChase ChaseState { get; set; }
    public EnemyKnockback KnockbackState { get; set; }
    #endregion

    private void Awake()
    {
        StateMachine = new EnemyStateMachine();

        IdleState = new EnemyIdle(this, StateMachine);
        ChaseState = new EnemyChase(this, StateMachine);
        KnockbackState = new EnemyKnockback(this, StateMachine);

        hurtbox.hitFromDirection.AddListener(OnHitFromDirection);
        health.healthReduced.AddListener(OnHealthReduced);
        health.healthEmptied.AddListener(OnHealthEmptied);
    }

    private void Start()
    {
        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        StateMachine.CurrentState.Update();
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    private void OnHitFromDirection(Vector3 hitDirection)
    {
        StateMachine.ChangeState(KnockbackState);
        KnockbackState.ApplyKnockBack(hitDirection);

    }

    public void OnLanded()
    {
        StateMachine.ChangeState(ChaseState);
    }

    private void OnHealthReduced()
    {
        particles.Play();
    }

    private void OnHealthEmptied()
    {
        particles.Play();
        avatar.SetActive(false);
        healthUI.SetActive(false);
        Destroy(gameObject, 1f);
    }
}
