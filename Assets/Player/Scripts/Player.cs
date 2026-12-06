using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player instance;
    [Header("Components")]
    public Transform pivot;
    public Animator animator;
    public InputActionReference moveInputAction;
    public InputActionReference jumpInputAction;
    public InputActionReference runInputAction;
    public InputActionReference glideInputAction;
    public InputActionReference springChargeAction;
    public InputActionReference springToggleAction;
    public InputActionReference blockInputAction;
    public CharacterController characterController;
    
    [Header("Movement")]
    public float walkSpeed = 8f;
    public float runSpeed = 12f;
    public float airMoveSpeed = 3f;
    public float groundAcceleration = 0.1f;
    public float airAcceleration = 0.05f;
    public float jumpHeight = 2.1f;
    public float gravity = -9.81f;
    public float glideVelocity = -5f;
    public float fallVelocity = 0f;
    public float springMultiplier = 1.0f;
    public float springMultiplierMax = 5.0f;
    public bool springActive = false;

    [Header("Unlocked Abilities")]
    public bool slingshotUnlocked = false;
    public bool firecrackersUnlocked = false;
    public bool glideUnlocked = false;
    public bool springUnlocked = false;

    [Header("Ground")]
    public Transform groundCheck;
    public Transform ceilingCheck;

    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public Vector3 velocity;
    public Hurtbox hurtbox;
    public GameObject parachute;
    public Health health;

    public enum AnimationTriggerType
    {
        Idle,
        Walk,
        Run,
        Jump,
        Glide,
    }

    #region State Machine 
    public PlayerStateMachine StateMachine { get; set; }
    public PlayerIdleState IdleState { get; set; }
    public PlayerWalkState WalkState { get; set; }
    public PlayerRunState RunState { get; set; }
    public PlayerJumpState JumpState { get; set; }
    public PlayerFallState FallState { get; set; }
    public PlayerGlideState GlideState { get; set; }

    #endregion

    public bool isGrounded;
    public bool isOnCeiling;
    private float targetSpeed;
    private Vector2 smoothedInputDirection;
    private Vector3 smoothedMoveDirection;
    public bool blocking;
    public float blockDuration = 0.5f;
    private float elapsedBlock = 0f;
    public float blockCooldown = 1f;
    private bool blockCooling;
    private float elapsedBlockCool = 0f;
    private void Awake()
    {
        instance = this;
        StateMachine = new PlayerStateMachine();

        IdleState = new PlayerIdleState(this, StateMachine);
        WalkState = new PlayerWalkState(this, StateMachine);
        RunState = new PlayerRunState(this, StateMachine);
        JumpState = new PlayerJumpState(this, StateMachine);
        FallState = new PlayerFallState(this, StateMachine);
        GlideState = new PlayerGlideState(this, StateMachine);

        hurtbox.hitFromDirection.AddListener(OnHitFromDirection);
        health.healthEmptied.AddListener(OnDead);
    }

    void Start()
    {
        targetSpeed = walkSpeed;
        StateMachine.Initialize(IdleState);
    }

    void Update()
    {
        HandleBLocking();

        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask, QueryTriggerInteraction.Ignore);
        animator.SetBool("Falling", !isGrounded);
        isOnCeiling = Physics.CheckSphere(ceilingCheck.position, groundDistance, groundMask, QueryTriggerInteraction.Ignore);

        if (springUnlocked)
        {
            CheckSpringToggle();
        }

        StateMachine.CurrentState.Update();

        Vector2 horVolocity = new Vector2(velocity.x, velocity.z);
        animator.SetFloat("Speed", horVolocity.magnitude / targetSpeed);
    }

    private void HandleBLocking()
    {
        elapsedBlock += Time.deltaTime;
        if (blockInputAction.action.WasPressedThisFrame())
        {
            if (!blockCooling)
            {
                blocking = true;
                elapsedBlock = 0f;
            }
        }
        else if (blockInputAction.action.WasReleasedThisFrame())
        {
            if (blocking)
            {
                blocking = false;
                blockCooling = true;
                elapsedBlockCool = 0f;
            }
        }
        else if (blockInputAction.action.IsPressed())
        {
            if (blocking)
            {
                elapsedBlock += Time.deltaTime;
                if (elapsedBlock > blockDuration)
                {
                    blocking = false;
                    blockCooling = true;
                    elapsedBlockCool = 0f;
                }
            }
        }

        if (blockCooling)
        {
            elapsedBlockCool += Time.deltaTime;
            if (elapsedBlockCool > blockCooldown)
            {
                blockCooling = false;
            }
        }

        health.blockDamage = blocking;
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    private void AnimationTriggerEvent(AnimationTriggerType triggerType)
    {
        StateMachine.CurrentState.AnimationTriggerEvent(triggerType);
    }

    #region Common State Methods
    public void UpdateVelocityGravity()
    {
        velocity.y += gravity * Time.deltaTime;
    }
    
    public void UpdateVelocityGliding()
    {
        velocity.y = glideVelocity;
    }
    public void ForceToGround()
    {
        velocity.y = -10f;
    }
    public void ApplyVelocity()
    {
        characterController.Move(velocity * Time.deltaTime);
    }
    public void UpdateMovementVelocity(Vector2 moveInputDirection, float acceleration)
    {
        smoothedInputDirection = Vector2.Lerp(smoothedInputDirection, moveInputDirection, acceleration * Time.deltaTime);

        if (moveInputDirection.magnitude < 0.1f)
        {
            moveInputDirection = Vector2.zero;
        }
        else
        {
            moveInputDirection = moveInputDirection.normalized;
        }

        Vector3 moveDirection = (transform.right * moveInputDirection.x + transform.forward * moveInputDirection.y).normalized;
        Vector3 targetVelocity = new Vector3();
        targetVelocity.y = velocity.y;
        targetVelocity.x = (moveDirection * targetSpeed).x;
        targetVelocity.z = (moveDirection * targetSpeed).z;
        velocity = Vector3.Lerp(velocity, targetVelocity, acceleration * Time.deltaTime);

        // Animate Avatar
        
        if (moveInputDirection.magnitude > 0.1f)
        {
            smoothedMoveDirection = Vector3.Lerp(smoothedMoveDirection, moveDirection, acceleration * Time.deltaTime);
            
            pivot.LookAt(pivot.position + smoothedMoveDirection, Vector3.up);
        }
        
        //animator.SetFloat("X", smoothedInputDirection.x);
        //animator.SetFloat("Y", smoothedInputDirection.y);
    }

    public void SetTargetSpeed(float newSpeed)
    {
        targetSpeed = newSpeed;
    }

    public void CheckSpringToggle()
    {
        if (springToggleAction.action.triggered)
        {
            springActive = !springActive;
        }
    }

    public void UpdateSpringCharge()
    {
        springMultiplier += 3.5f * Time.deltaTime;
        if(springMultiplier > springMultiplierMax)
        {
            springMultiplier = springMultiplierMax;
        }
    }

    private void OnHitFromDirection(Vector3 direction)
    {
        animator.SetTrigger("GotHit");
    }

    void OnDead()
    {
        WinLoseScreen.instance.Die();
    }
    #endregion

}
