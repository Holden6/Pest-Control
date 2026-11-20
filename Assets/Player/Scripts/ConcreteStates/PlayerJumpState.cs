using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.velocity.y = Mathf.Sqrt(player.jumpHeight * player.springMultiplier * -2f * player.gravity);
        player.springMultiplier = 1.0f;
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
        // Switch to the Fall State if player is moving downwards
        if (player.velocity.y < 0)
        {
            playerStateMachine.ChangeState(player.FallState);
            return;
        }
        if (player.isOnCeiling)
        {
            player.velocity.y = 0;
            player.ApplyVelocity();
            playerStateMachine.ChangeState(player.FallState);
            return;
        }
    }

    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
