using UnityEngine;

public class PlayerGlideState : PlayerState
{

    public PlayerGlideState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.parachute.SetActive(true);
        player.velocity = player.characterController.velocity;
    }

    public override void Exit()
    {
        base.Exit();
        player.parachute.SetActive(false);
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

        // Apply Velocity & w/ Reduced Gravity
        player.UpdateVelocityGliding();
        player.ApplyVelocity();

        //Debug.Log("Gliding");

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

        // Switch to the Fall State if player stops gliding
        if (!player.glideInputAction.action.inProgress)
        {
            //Debug.Log("To Falling");
            playerStateMachine.ChangeState(player.FallState);
            return;
        }
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
