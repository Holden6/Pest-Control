using System.Collections.Generic;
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

    static List<Vase> allVases;
    public bool broken;
    private void Awake()
    {
        //hurtbox.hitFromDirection.AddListener(Break);
        hurtbox.hitByType.AddListener(HitByType);

        if (allVases == null)
        {
            allVases = new List<Vase>();
        }
        allVases.Add(this);
    }

    void Break()
    {
        intactVase.SetActive(false);
        breakVase.SetActive(true);
        breakAnimator.SetTrigger("Break");
        Destroy(collision);

        coinDrop.SetActive(true);
        cheeseDrop.SetActive(true);
        broken = true;
        Destroy(breakVase, destroyDelay);
    }

    void HitByType(int type)
    {
        if (type == 0)
        {
            Break();
        }
    }

    public void Initialize()
    {
        if (broken)
        {
            intactVase.SetActive(false);
            Destroy(collision);
            Destroy(breakVase);
        }
    }

    public static bool[] GetSaveData()
    {

        allVases.Sort(SortVases);
        bool[] defeatArr = new bool[allVases.Count];
        for (int i = 0; i < allVases.Count; i++)
        {
            defeatArr[i] = allVases[i].broken;

        }
        return defeatArr;
    }

    public static void LoadData(bool[] defeatArr)
    {
        allVases.Sort(SortVases);
        print("GetSaveData Outposts");
        for (int i = 0; i < defeatArr.Length; i++)
        {
            allVases[i].broken = defeatArr[i];
            allVases[i].Initialize();
        }
    }

    static int SortVases(Vase a, Vase b)
    {
        if (a.transform.position.x > b.transform.position.x)
        {
            return -1;
        }
        else if (a.transform.position.x < b.transform.position.x)
        {
            return 1;
        }
        else
        {
            if (a.transform.position.z > b.transform.position.z)
            {
                return -1;
            }
            else if (a.transform.position.z < b.transform.position.z)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }

    private void OnDestroy()
    {
        allVases.Remove(this);
    }

}
