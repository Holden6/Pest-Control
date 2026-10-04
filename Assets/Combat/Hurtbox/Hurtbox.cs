using UnityEngine;
using UnityEngine.Events;

public class Hurtbox : MonoBehaviour
{
    public UnityEvent<Vector3> knockedback;
    public Health health;

    public void Damage(float amount)
    {
        health.Damage(amount);
    }
    public void Damage(float amount, Vector3 knockbackDirection)
    {
        health.Damage(amount);
        knockedback.Invoke(knockbackDirection);
    }
}
