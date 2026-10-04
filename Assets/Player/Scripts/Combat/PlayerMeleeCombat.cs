using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeCombat : MonoBehaviour
{
    public InputActionReference attackInputAction;
    public Hitbox hitbox;

    void Update()
    {
        if (attackInputAction.action.triggered)
        {
            Attack();
        }
    }

    void Attack()
    {
        hitbox.HitOverlapping();
    }
}
