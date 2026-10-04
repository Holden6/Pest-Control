using UnityEngine;

public class PlayerStateMachine
{
    public PlayerState CurrentState { get; set; }
    public void Initialize(PlayerState startingState)
    {
        CurrentState = startingState;
        CurrentState.Enter();
    }

    public void ChangeState(PlayerState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        //MonoBehaviour.print($"Changed state to {CurrentState.GetType().Name}");
        CurrentState.Enter();
    }
}
