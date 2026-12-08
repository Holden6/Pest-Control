using System.Collections.Generic;
using UnityEngine;

public class BasicOutpost : MonoBehaviour
{
    public Health health;
    public ParticleSystem hitParticles;
    public GameObject outpostStructure;
    public GameObject cheeseDrop;
    public GameObject coinDrop;
    public GameObject abilityDrop;
    public bool defeated;
    public WeightedSpawner[] spawners;

    static List<BasicOutpost> allOutposts;

    private void Awake()
    {
        health.healthEmptied.AddListener(Defeated);
        health.healthReduced.AddListener(hitParticles.Play);

        if (allOutposts == null)
        {
            allOutposts = new List<BasicOutpost>();
        }
        allOutposts.Add(this);
    }
    public void Initialize()
    {
        if (defeated)
        {
            print("defeated!!!!!!!!!!!!!!!!");
            Destroy(outpostStructure);
            for (int i = 0; i < spawners.Length; i++)
            {
                spawners[i].numToSpawn = 0;
            }
        }
        else
        {
            print("not defeated");
        }
    }

    void Defeated()
    {
        cheeseDrop.SetActive(true);
        coinDrop.SetActive(true);
        if (abilityDrop != null)
        {
            abilityDrop.SetActive(true);
        }
        
        Destroy(outpostStructure);
        defeated = true;
    }

    public static bool[] GetSaveData()
    {
        
        allOutposts.Sort(SortOutPosts);
        bool[] defeatArr = new bool[allOutposts.Count];
        for (int i = 0; i < allOutposts.Count; i++)
        {
            defeatArr[i] = allOutposts[i].defeated;
            
        }
        return defeatArr;
    }

    public static void LoadData(bool[] defeatArr)
    {
        allOutposts.Sort(SortOutPosts);
        print("GetSaveData Outposts");
        for (int i = 0; i < defeatArr.Length; i++)
        {
            allOutposts[i].defeated = defeatArr[i];
            allOutposts[i].Initialize();
        }
    }

    static int SortOutPosts(BasicOutpost a, BasicOutpost b)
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
        allOutposts.Remove(this);
    }
}
