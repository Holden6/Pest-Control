using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.velocity = Vector3.zero;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        if (!player.isGrounded)
        {
            playerStateMachine.ChangeState(player.FallState);
        }
        if (moveInputDirection.magnitude > 0.1f)
        {
            playerStateMachine.ChangeState(player.WalkState);
            return;
        }
        if (player.jumpInputAction.action.triggered)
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
