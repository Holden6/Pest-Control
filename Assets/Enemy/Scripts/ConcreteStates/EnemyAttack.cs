using UnityEngine;

public class EnemyAttack : EnemyState
{
    private bool mirrored;
    private float timeSinceAttempt = 0f;
    private bool swinging = false;
    public EnemyAttack(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        enemy.navAgent.SetDestination(enemy.transform.position);
        swinging = false;
        timeSinceAttempt = 0f;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (!swinging && enemy.timeSinceAttack > enemy.attackCooldown)
        {
            TryToAttack();
        }
        if (swinging)
        {
            timeSinceAttempt += Time.deltaTime;
        }
        if (swinging && timeSinceAttempt > 0.5f)
        {
            enemy.hitbox.HitOverlapping();
            swinging = false;
        }
        CheckAttack();
    }
    private void TryToAttack()
    {
        swinging = true;
        enemy.timeSinceAttack = 0f;
        timeSinceAttempt = 0f;
        enemy.animator.SetTrigger("Hit");
        enemy.animator.SetBool("MirrorHit", mirrored);
        mirrored = !mirrored;
    }

    private void CheckAttack()
    {
        float distanceToPlayer = (enemy.transform.position - Player.instance.transform.position).magnitude;

        if (distanceToPlayer <= enemy.attackDistance) return;

        enemy.StateMachine.ChangeState(enemy.ChaseState);
    }
}
