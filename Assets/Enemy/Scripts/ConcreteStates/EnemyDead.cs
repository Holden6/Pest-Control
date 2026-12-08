using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EnemyDead : EnemyState
{
    bool dead;
    public EnemyDead(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        
    }
    public override void Enter()
    {
        base.Enter();
        if (dead) return;
        dead = true;
        enemy.particles.Play();
        enemy.animator.SetBool("Dead", true);
        enemy.healthUI.SetActive(false);

        enemy.drop1.SetActive(true);
        enemy.drop1.transform.SetParent(null);
        if(enemy.drop2 != null)
        {
            enemy.drop2.SetActive(true);
            enemy.drop2.transform.SetParent(null);
        }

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
