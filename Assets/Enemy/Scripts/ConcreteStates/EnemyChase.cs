using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyChase : EnemyState
{
    public EnemyChase(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        enemy.navAgent.speed = enemy.chaseSpeed;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        enemy.navAgent.SetDestination(Player.instance.transform.position);
        RaycastToPlayer();
        CheckAttack();
    }

    private void CheckAttack()
    {
        float distanceToPlayer = (enemy.transform.position - Player.instance.transform.position).magnitude;

        if (distanceToPlayer > enemy.attackDistance) return;
        if (enemy.timeSinceAttack < enemy.attackCooldown) return;

        enemy.StateMachine.ChangeState(enemy.AttackState);
    }

    private void RaycastToPlayer()
    {

        Vector3 directionToPlayer = (Player.instance.transform.position - enemy.viewTransform.position).normalized;
        if (Vector3.Angle(enemy.transform.forward, directionToPlayer) > 80f) return;


        RaycastHit hit;
        Physics.Raycast(enemy.viewTransform.position, directionToPlayer, out hit, enemy.viewDistance);

        if (hit.transform && hit.transform.root.gameObject != Player.instance.gameObject)
        {
            enemy.StateMachine.ChangeState(enemy.IdleState);
        }

    }

}
