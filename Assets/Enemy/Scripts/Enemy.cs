using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("Vision Settings")]
    public Transform viewTransform;
    public float viewDistance = 50f;
    public float smellDistance = 10f;
    [Space(10)]
    [Header("Speed Settings")]
    public float chaseSpeed = 7f;
    public float roamSpeed = 2f;

    [Space(10)]
    [Header("Attack Settings")]
    public float attackCooldown = 1f;
    public float attackDamage = 20f;
    public float attackDistance = 1.5f;
    public float timeSinceAttack = 0f;
    [Space(10)]
    [Header("Outpost Settings")]
    public Outpost outpost;
    public GameObject cheese;
    [Space(10)]
    public CheeseFinder cheeseFinder;
    public GameObject cheesePrefab;

    public Animator animator;
    public Collider rbCollider;
    public GameObject avatar;
    public GameObject healthUI;
    public Hurtbox hurtbox;
    public Hitbox hitbox;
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
    public EnemyAttack AttackState { get; set; }
    public EnemyDead DeadState { get; set; }
    public EnemyCarry CarryState { get; set; }
    public EnemyRoam RoamState { get; set; }
    #endregion

    private void Awake()
    {
        StateMachine = new EnemyStateMachine();

        IdleState = new EnemyIdle(this, StateMachine);
        ChaseState = new EnemyChase(this, StateMachine);
        KnockbackState = new EnemyKnockback(this, StateMachine);
        AttackState = new EnemyAttack(this, StateMachine);
        DeadState = new EnemyDead(this, StateMachine);
        CarryState = new EnemyCarry(this, StateMachine);
        RoamState = new EnemyRoam(this, StateMachine);

        hurtbox.hitFromDirection.AddListener(OnHitFromDirection);
        health.healthReduced.AddListener(OnHealthReduced);
        health.healthEmptied.AddListener(OnHealthEmptied);
        cheeseFinder.FoundFood.AddListener(OnCheeseFound);
    }

    private void Start()
    {
        StateMachine.Initialize(RoamState);
        outpost = Outpost.instance;
    }

    private void Update()
    {
        if (StateMachine.CurrentState != DeadState)
        {
            avatar.transform.localRotation = Quaternion.identity;
            avatar.transform.localPosition = Vector3.zero;
        }
        
        float speedMag = Mathf.Clamp01(navAgent.velocity.magnitude / chaseSpeed);
        animator.SetFloat("Speed", speedMag);
        timeSinceAttack += Time.deltaTime;
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        animator.SetBool("Falling", !isGrounded);
        StateMachine.CurrentState.Update();
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    private void OnHitFromDirection(Vector3 hitDirection)
    {
        if (StateMachine.CurrentState != DeadState)
        {
            StateMachine.ChangeState(KnockbackState);
            KnockbackState.ApplyKnockBack(hitDirection);
        }
    }

    public void OnLanded()
    {
        if (StateMachine.CurrentState != DeadState)
        {
            StateMachine.ChangeState(ChaseState);
        }
    }

    private void OnHealthReduced()
    {
        particles.Play();
    }

    private void OnHealthEmptied()
    {
        StateMachine.ChangeState(DeadState);
    }
   
    private void OnCheeseFound(Transform cheese)
    {
        if (StateMachine.CurrentState == RoamState)
        {
            RoamState.SetTarget(cheese);
        }
    }

}
