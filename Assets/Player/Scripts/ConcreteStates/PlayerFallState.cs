using UnityEngine;

public class PlayerFallState : PlayerState
{

    public PlayerFallState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.velocity = player.characterController.velocity;
    }
 
    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        // Handle In-Air Movement
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        if (moveInputDirection.magnitude > 0.1f)
        {
            player.UpdateMovementVelocity(moveInputDirection, player.airAcceleration);
        }

        // Apply Velocity & Gravity
        player.UpdateVelocityGravity();
        player.ApplyVelocity();

        // Handle State Change
        CheckStateChange();
    }

    private void CheckStateChange()
    {
        // Switch to the Idle State if player is grounded
        if (player.isGrounded)
        {
            playerStateMachine.ChangeState(player.IdleState);
            return;
        }

        // Switch to the Glide State if player tries to glide
        if (player.glideUnlocked && player.glideInputAction.action.inProgress)
        {
            playerStateMachine.ChangeState(player.GlideState);
            return;
        }
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
