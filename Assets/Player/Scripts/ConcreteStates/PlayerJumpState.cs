using UnityEngine;

public class PlayerJumpState : PlayerState
{
    private Vector3 velocity;

    public PlayerJumpState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        velocity = player.characterController.velocity;
        velocity.y = Mathf.Sqrt(player.jumpHeight * -2f * player.gravity);
        player.characterController.Move(velocity * Time.deltaTime);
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
            player.characterController.Move(moveDirection * player.walkSpeed * Time.deltaTime);
        }
        

        velocity.y += player.gravity * Time.deltaTime;
        player.characterController.Move(velocity * Time.deltaTime);

        if (velocity.y < 0)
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
