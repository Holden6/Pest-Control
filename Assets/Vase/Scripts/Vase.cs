using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject intactVase;
    public GameObject breakVase;
    public Animator breakAnimator;
    public Hurtbox hurtbox;

    public GameObject collision;
    public float destroyDelay = 6f;

    public GameObject coinDrop;
    public GameObject cheeseDrop;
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

        coinDrop.SetActive(true);
        cheeseDrop.SetActive(true);

        Destroy(breakVase, destroyDelay);
    }

    void HitByType(int type)
    {
        if (type == 0)
        {
            Break();
        }
    }

}
