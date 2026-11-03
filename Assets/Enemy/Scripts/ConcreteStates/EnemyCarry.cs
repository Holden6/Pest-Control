using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyCarry : EnemyState
{
    bool reachedOutpost;
    public EnemyCarry(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        reachedOutpost = false;
        enemy.navAgent.SetDestination(enemy.outpost.transform.position);
        enemy.cheese.SetActive(true);
    }

    public override void Exit()
    {
        base.Exit();
        enemy.cheese.SetActive(false);
        if (!reachedOutpost)
        {
            MonoBehaviour.Instantiate(enemy.cheesePrefab, enemy.transform.position, enemy.transform.rotation);
        }
    }

    public override void Update()
    {
        base.Update();
        if ((enemy.transform.position - enemy.outpost.transform.position).magnitude < 5f) 
        {
            reachedOutpost = true;
            enemy.StateMachine.ChangeState(enemy.RoamState);
        }
        //RaycastToPlayer();
    }

    private void RaycastToPlayer()
    {

        Vector3 directionToPlayer = (Player.instance.transform.position - enemy.viewTransform.position).normalized;
        if (Vector3.Angle(enemy.transform.forward, directionToPlayer) > 80f) return;


        RaycastHit hit;
        Physics.Raycast(enemy.viewTransform.position, directionToPlayer, out hit, enemy.viewDistance);

        if (hit.transform.root.gameObject == Player.instance.gameObject)
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
        }

    }
}
