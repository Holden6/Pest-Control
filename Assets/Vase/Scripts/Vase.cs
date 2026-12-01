using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject intactVase;
    public GameObject breakVase;
    public Animator breakAnimator;
    public Hurtbox hurtbox;

    private void Awake()
    {
        //hurtbox.hitFromDirection.AddListener(Break);
        hurtbox.hitByType.AddListener(HitByType);
    }

    void Break()
    {
        intactVase.SetActive(false);
        breakVase.SetActive(true);
        breakAnimator.SetTrigger("Break");

    }

    void HitByType(int type)
    {
        if (type == 0)
        {
            Break();
        }
    }

}
