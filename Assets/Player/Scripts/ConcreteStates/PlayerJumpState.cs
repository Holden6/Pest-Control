using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        player.velocity.y = Mathf.Sqrt(player.jumpHeight * -2f * player.gravity);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        Vector2 moveInputDirection = player.moveInputAction.action.ReadValue<Vector2>();
        if (moveInputDirection.magnitude > 0.1f)
        {
            moveInputDirection = moveInputDirection.normalized;
            Vector3 moveDirection = (player.transform.right * moveInputDirection.x + player.transform.forward * moveInputDirection.y).normalized;
            player.velocity.x = (moveDirection * player.walkSpeed).x;
            player.velocity.z = (moveDirection * player.walkSpeed).z;
        }


        player.velocity.y += player.gravity * Time.deltaTime;
        player.characterController.Move(player.velocity * Time.deltaTime);

        if (player.velocity.y < 0)
        {
            playerStateMachine.ChangeState(player.FallState);
            return;
        }
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
