using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyRoam : EnemyState
{
    private Vector3 randomPosition;
    private float searchRange = 30f;
    private bool hasCheeseTarget;
    private Transform target;
    public EnemyRoam(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        target = null;
        hasCheeseTarget = false;
        enemy.navAgent.speed = enemy.roamSpeed;
        SetRandomTarget();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (!hasCheeseTarget && (!enemy.navAgent.hasPath || enemy.navAgent.remainingDistance < 1f))
        {
            SetRandomTarget();
        }

        if (target == null)
        {
            hasCheeseTarget = false;
        }

        if (hasCheeseTarget && (enemy.transform.position - target.position).magnitude < 1f)
        {
            MonoBehaviour.Destroy(target.gameObject);
            enemy.StateMachine.ChangeState(enemy.CarryState);
            hasCheeseTarget = false;
            target = null;
        }
    }

    private void SetRandomTarget()
    {
        randomPosition = enemy.transform.position + new Vector3(Random.Range(-searchRange, searchRange), 0, Random.Range(-searchRange, searchRange));
        enemy.navAgent.SetDestination(randomPosition);
    }

    public void SetTarget(Transform target)
    {
        if (hasCheeseTarget) return;
        this.target = target;
        hasCheeseTarget = true;
        enemy.navAgent.SetDestination(target.position);
    }
}
