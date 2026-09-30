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
        if (player.jumpInputAction.action.triggered)
        {
            playerStateMachine.ChangeState(player.JumpState);
            return;
        }
        if (moveInputDirection.magnitude < 0.1f)
        {
            playerStateMachine.ChangeState(player.IdleState);
            return;
        }

        moveInputDirection = moveInputDirection.normalized;
        Vector3 moveDirection = (player.transform.right * moveInputDirection.x + player.transform.forward * moveInputDirection.y).normalized;
        player.velocity = moveDirection * player.walkSpeed;
        player.characterController.Move(player.velocity * Time.deltaTime);
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
