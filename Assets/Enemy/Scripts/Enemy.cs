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

        RaycastToPlayer();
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
    
    private void RaycastToPlayer()
    {
        if (StateMachine.CurrentState == KnockbackState) return;

        Vector3 directionToPlayer = (Player.instance.transform.position - viewTransform.position).normalized;
        if (Vector3.Angle(transform.forward, directionToPlayer) > 80f) return;

        print("Angle to player is ok");
        
        RaycastHit hit;
        Physics.Raycast(viewTransform.position, directionToPlayer, out hit, viewDistance);
        
        if (StateMachine.CurrentState != ChaseState && hit.transform.root.gameObject == Player.instance.gameObject)
        {
            StateMachine.ChangeState(ChaseState);
        }
        else if (StateMachine.CurrentState == ChaseState && hit.transform.root.gameObject != Player.instance.gameObject)
        {
            StateMachine.ChangeState(IdleState);
        }
    }

    private void OnSensePlayer(Transform player)
    {
        StateMachine.ChangeState(ChaseState);
    }

    private void OnLosePlayer(Transform player)
    {
        StateMachine.ChangeState(IdleState);
    }
}
