using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeCombat : MonoBehaviour
{
    public Animator animator;
    public InputActionReference attackInputAction;
    public Hitbox hitbox;
    bool mirrored;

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
        animator.SetBool("MirrorHit", mirrored);
        animator.SetTrigger("Hit");
        mirrored = !mirrored;
    }
}
