using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PlayerWalkState : PlayerState
{
    public PlayerWalkState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.SetTargetSpeed(player.walkSpeed);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        // Apply Movement
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        player.UpdateMovementVelocity(moveInputDirection, player.groundAcceleration);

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

        // Switch to the Run State if player tries to run
        if (player.runInputAction.action.IsPressed())
        {
            playerStateMachine.ChangeState(player.RunState);
            return;
        }

        // Switch to the Sneak State if player tries to sneak
        if (player.sneakInputAction.action.IsPressed())
        {
            playerStateMachine.ChangeState(player.SneakState);
            return;
        }

        // Switch to the Idle State if player stops trying to move
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        if (moveInputDirection.magnitude < 0.1f)
        {
            playerStateMachine.ChangeState(player.IdleState);
            return;
        }
    }

    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
