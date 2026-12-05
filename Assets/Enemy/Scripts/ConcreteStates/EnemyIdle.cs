using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyIdle : EnemyState
{
    public EnemyIdle(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        enemy.navAgent.SetDestination(enemy.transform.position);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        RaycastToPlayer();
    }

    private void RaycastToPlayer()
    {

        Vector3 directionToPlayer = (Player.instance.transform.position - enemy.viewTransform.position).normalized;
        if (Vector3.Angle(enemy.transform.forward, directionToPlayer) > 80f) return;


        RaycastHit hit;
        Physics.Raycast(enemy.viewTransform.position, directionToPlayer, out hit, enemy.viewDistance);

        if (hit.transform != null && hit.transform.root.gameObject == Player.instance.gameObject)
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
        }

    }

}