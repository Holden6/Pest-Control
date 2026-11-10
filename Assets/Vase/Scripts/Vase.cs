using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject intactVase;
    public GameObject breakVase;
    public Animator breakAnimator;
    public Hurtbox hurtbox;

    private void Awake()
    {
        hurtbox.hitFromDirection.AddListener(Break);
    }

    void Break(Vector3 dir)
    {
        intactVase.SetActive(false);
        breakVase.SetActive(true);
        breakAnimator.SetTrigger("Break");

    }

    
}
