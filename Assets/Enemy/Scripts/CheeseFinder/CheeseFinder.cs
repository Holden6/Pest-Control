using UnityEngine;
using UnityEngine.Events;

public class CheeseFinder : MonoBehaviour
{
    public UnityEvent<Transform> FoundFood;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Food"))
        {
            FoundFood.Invoke(other.transform);
        }
    }
}
