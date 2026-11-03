using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EnemyDead : EnemyState
{
    public EnemyDead(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        
    }
    public override void Enter()
    {
        base.Enter();
        enemy.particles.Play();
        enemy.animator.SetBool("Dead", true);
        enemy.healthUI.SetActive(false);

        MonoBehaviour.Destroy(enemy.gameObject, 5f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }
}
