using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();


        player.UpdateMovementVelocity(Vector3.zero, player.groundAcceleration);
        // Apply Velocity & Grounding Force
        player.ForceToGround();
        player.ApplyVelocity();

        // Handle State Change
        CheckStateChange();
    }
    private void CheckStateChange()
    {
        // Switch to the Fall State if player is not grounded
        if (!player.isGrounded)
        {
            playerStateMachine.ChangeState(player.FallState);
            return;
        }

        // Switch to the Walk State if player trying to move
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        if (moveInputDirection.magnitude > 0.1f)
        {
            playerStateMachine.ChangeState(player.WalkState);
            return;
        }

        //Check for spring charge before Jump if applicable
        if (player.springUnlocked && player.springActive)
        {
            if (player.springChargeAction.action.inProgress)
            {
                player.UpdateSpringCharge();
            }
            else if (player.springChargeAction.action.WasReleasedThisFrame())
            {
                playerStateMachine.ChangeState(player.JumpState);
                return;
            }
        }

        // Switch to the Jump State if player tries to jump
        else if (player.jumpInputAction.action.triggered)
        {
            playerStateMachine.ChangeState(player.JumpState);
            return;
        }
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
