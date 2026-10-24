using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeCombat : MonoBehaviour
{
    public Animator animator;
    public InputActionReference attackInputAction;
    public InputActionReference meleeToggleInputAction;
    public Hitbox hitbox;
    public bool meleeActive = false;
    bool mirrored;

    private void Start()
    {
        if (this.GetComponent<PlayerRangedCombat>().rangedActive)
        {
            this.GetComponent<PlayerRangedCombat>().rangedActive = false;
        }
        meleeActive = !meleeActive;
    }
    void Update()
    {
        if(meleeToggleInputAction.action.triggered)
        {
            if (this.GetComponent<PlayerRangedCombat>().rangedActive)
            {
                this.GetComponent<PlayerRangedCombat>().rangedActive = false;
            }
            meleeActive = !meleeActive;
        }

        if (attackInputAction.action.triggered && meleeActive)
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
