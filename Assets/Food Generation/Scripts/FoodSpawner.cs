using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public Transform foodSpotParent;
    public GameObject foodItem;
    public int numFood = 5;
    void Start()
    {
        SpawnFood();
    }

    // Spawn "numFood" "foodItem"'s on random food spots (Children of "foodSpotParent")
    private void SpawnFood()
    {
        int numSpots = foodSpotParent.childCount;
        int[] ranIndexArray = GetRandomIndexArray(numSpots);
        int actualNumFood = (numFood < numSpots)? numFood : numSpots;

        for (int i = 0; i < actualNumFood; i++)
        {
            GameObject newFoodItem = Instantiate(foodItem, transform);
            newFoodItem.transform.position = foodSpotParent.GetChild(ranIndexArray[i]).transform.position;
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
