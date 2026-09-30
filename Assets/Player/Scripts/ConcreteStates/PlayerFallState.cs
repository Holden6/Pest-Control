using UnityEngine;

public class PlayerFallState : PlayerState
{
    private Vector3 velocity;

    public PlayerFallState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        velocity = player.characterController.velocity;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        velocity.y += player.gravity * Time.deltaTime;
        player.characterController.Move(velocity * Time.deltaTime);
        if (player.characterController.isGrounded)
        {
            playerStateMachine.ChangeState(player.IdleState);
        }
    }
    public override void AnimationTriggerEvent(Player.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }
}
