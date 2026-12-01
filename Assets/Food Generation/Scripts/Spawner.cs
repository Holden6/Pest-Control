using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform spotParent;
    public GameObject item;
    public int numItemsToSpawn = 5;
    void Start()
    {
        SpawnFood();
    }

    // Spawn "numItemsToSpawn" "item"'s on random spots (Children of "spotParent")
    private void SpawnFood()
    {
        int numSpots = spotParent.childCount;
        int[] ranIndexArray = GetRandomIndexArray(numSpots);
        int actualNumItems = (numItemsToSpawn < numSpots)? numItemsToSpawn : numSpots;

        for (int i = 0; i < actualNumItems; i++)
        {
            Instantiate(item, spotParent.GetChild(ranIndexArray[i]).transform.position, item.transform.rotation);
            Enemy enemy = item.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.spawnPoint = spotParent.GetChild(ranIndexArray[i]).GetComponent<SpawnPoint>();
            }
            FoodPickup food = item.GetComponent<FoodPickup>();
            if (food != null)
            {
                food.spawnPoint = spotParent.GetChild(ranIndexArray[i]).GetComponent<SpawnPoint>();
            }
        }
    }

    private int[] GetRandomIndexArray(int n)
    {
        int[] ranIndexArray = new int[n];
        for (int i = 0; i < n; i++)
        {
            ranIndexArray[i] = i;
        }

        for (int i = 0; i < n; i++)
        {
            int tmp = ranIndexArray[i];
            int r = Random.Range(i, n);
            ranIndexArray[i] = ranIndexArray[r];
            ranIndexArray[r] = tmp;
        }
        return ranIndexArray;
    }
}
