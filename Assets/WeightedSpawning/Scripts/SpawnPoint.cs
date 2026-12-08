using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnPoint : MonoBehaviour
{
    static List<SpawnPoint> allSpawnPoints;
    public float weight = 1f;
    private void Awake()
    {
        if (allSpawnPoints == null)
        {
            allSpawnPoints = new List<SpawnPoint>();
        }
        allSpawnPoints.Add(this);
    }
    public void IncWeight()
    {
        weight += 0.4f;
        weight = Mathf.Clamp(weight, 0f, 1f);
    }

    public void DecWeight()
    {
        weight = 0f;
        weight = Mathf.Clamp(weight, 0f, 1f);
    }

    public static float[] GetSaveData()
    {
        allSpawnPoints.Sort(SortPoints);
        float[] weights = new float[allSpawnPoints.Count];
        for (int i = 0; i < allSpawnPoints.Count; i++ )
        {
            weights[i] = allSpawnPoints[i].weight;
        }
        return weights;
    }

    public static void LoadWeights(float[] weights)
    {
        allSpawnPoints.Sort(SortPoints);
        print("weights " + weights.Length);
        print("points " + allSpawnPoints.Count);
        for (int i = 0; i < weights.Length;i++)
        {
            allSpawnPoints[i].weight = weights[i];
            allSpawnPoints[i].IncWeight();
        }
    }

    static int SortPoints(SpawnPoint a, SpawnPoint b)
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
        allSpawnPoints.Remove(this);
    }
}
