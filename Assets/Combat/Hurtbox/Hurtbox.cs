using UnityEngine;
using UnityEngine.Events;

public class Hurtbox : CombatBox
{
    public UnityEvent<Vector3> hitFromDirection;
    public UnityEvent<int> hitByType;
    public Health health;

    public void Damage(float amount)
    {
        health.Damage(amount);
    }
    public void Damage(float amount, Vector3 knockbackDirection)
    {
        health.Damage(amount);
        hitFromDirection.Invoke(knockbackDirection);
    }

    public void Damage(float amount, Vector3 knockbackDirection, int type)
    {
        health.Damage(amount);
        hitFromDirection.Invoke(knockbackDirection);
        hitByType.Invoke(type);
    }
}
