using UnityEngine;

public class EnemyKnockback : EnemyState
{
    private float knockbackSpeed = 5f;
    private float knockbackHeight = 2f;
    private float elapsedTime;
    private float minTime = 0.1f;
    public EnemyKnockback(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {

    }

    public override void Enter()
    {
        base.Enter();
        enemy.navAgent.enabled = false;
        enemy.rb.useGravity = false;
        enemy.rb.isKinematic = false;
        enemy.rbCollider.enabled = true;
        elapsedTime = 0.0f;
    }

    public override void Exit()
    {
        base.Exit();
        enemy.navAgent.enabled = true;
        enemy.rb.useGravity = false;
        enemy.rb.isKinematic = true;
        enemy.rbCollider.enabled = false;
    }

    public override void Update()
    {
        base.Update();
        if (elapsedTime > minTime && enemy.isGrounded)
        {
            enemy.OnLanded();
        }
        elapsedTime += Time.deltaTime;
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        enemy.rb.AddForce(new Vector3(0, enemy.gravity, 0), ForceMode.Acceleration);
    }

    public void ApplyKnockBack(Vector3 knockbackDirection)
    {
        Vector3 velocity = new Vector3(knockbackDirection.x, 0, knockbackDirection.z).normalized * knockbackSpeed;
        if (enemy.isGrounded)
        {
            velocity.y = Mathf.Sqrt(knockbackHeight * -2f * enemy.gravity);
            enemy.rb.AddForce(velocity, ForceMode.VelocityChange);
        }
        else
        {
            velocity.y = 0;
            enemy.rb.AddForce(velocity * 2f, ForceMode.Impulse);
        }
        //enemy.rb.AddForce(velocity, ForceMode.Impulse);
    }
}
