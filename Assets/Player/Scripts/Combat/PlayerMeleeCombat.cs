using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeCombat : MonoBehaviour
{
    public Animator animator;
    public InputActionReference attackInputAction;
    public InputActionReference meleeToggleInputAction;
    public Hitbox hitbox;
    public bool meleeActive = false;
    public float hitCooldown = 0.5f;
    bool mirrored;

    private float elapsedHit;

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

        if (attackInputAction.action.triggered && meleeActive && elapsedHit > hitCooldown)
        {
            Attack();
        }
        elapsedHit += Time.deltaTime;
    }

    void Attack()
    {
        hitbox.HitOverlapping();
        animator.SetBool("MirrorHit", mirrored);
        animator.SetTrigger("Hit");
        mirrored = !mirrored;
        elapsedHit = 0f;
    }
}
