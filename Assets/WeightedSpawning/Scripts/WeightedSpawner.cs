using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class WeightedSpawner : MonoBehaviour
{
    public GameObject spawnItem;
    public BasicOutpost outpost;
    public int numToSpawn;
    List<SpawnPoint> spawnPoints;
    void Start()
    {
        GetSpawnPoints();
        Spawn();
    }

    void GetSpawnPoints()
    {
        spawnPoints = new List<SpawnPoint>();
        int n = transform.childCount;
        for (int i = 0; i < n; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null) continue;

            SpawnPoint spawnPoint = child.GetComponent<SpawnPoint>();
            if (spawnPoint == null) continue;

            spawnPoints.Add(spawnPoint);
        }
    }

    [ContextMenu("Run Spawn")]
    void Spawn()
    {
        spawnPoints.Sort(SortWeight);
        List<SpawnPoint> pointList = new List<SpawnPoint>(spawnPoints);
        for (int i = 0; i < Mathf.Min(numToSpawn, spawnPoints.Count); i++)
        {
            int a = Random.Range(0, pointList.Count);
            int b = Random.Range(0, pointList.Count);
            int c = Random.Range(0, pointList.Count);
            int lower = Mathf.Min(a, b, c);

            SpawnPoint point = pointList[lower];
            pointList.Remove(point);
            SpawnAtPoint(point);
        }
        
    }

    void SpawnAtPoint(SpawnPoint point)
    {
        GameObject newItem = Instantiate(spawnItem);
        newItem.transform.position = point.transform.position;

        Enemy enemy = newItem.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.spawnPoint = point;
            enemy.outpost = outpost;
            enemy.navAgent.Warp(point.transform.position);
        }
        FoodPickup food = newItem.GetComponent<FoodPickup>();
        if (food != null)
        {
            food.spawnPoint = point;
        }
    }

    int SortWeight(SpawnPoint a, SpawnPoint b)
    {
        if (a.weight > b.weight)
        {
            return -1;
        }
        else if (a.weight < b.weight)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }
}
