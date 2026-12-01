using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public float weight = 1f;

    public void IncWeight()
    {
        weight += 0.2f;
        weight = Mathf.Clamp(weight, 0f, 1f);
    }

    public void DecWeight()
    {
        weight = 0f;
        weight = Mathf.Clamp(weight, 0f, 1f);
    }
}
