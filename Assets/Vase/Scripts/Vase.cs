using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject intactVase;
    public GameObject breakVase;
    public Animator breakAnimator;
    public Hurtbox hurtbox;

    public GameObject collision;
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
        Destroy(collision);
    }

    void HitByType(int type)
    {
        if (type == 0)
        {
            Break();
        }
    }

}
