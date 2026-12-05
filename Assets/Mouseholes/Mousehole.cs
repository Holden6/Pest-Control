using UnityEngine;

public class Mousehole : MonoBehaviour
{
    public bool isTP = false;
    public Transform destination;

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled) return;
        if (other.CompareTag("Player"))
        {
            if (isTP)
            {
                CharacterController controller = other.GetComponent<CharacterController>();

                if (controller != null)
                {
                    controller.enabled = false;
                    other.transform.position = destination.position;
                    controller.enabled = true;
                }
                else
                {
                    other.transform.position = destination.position;
                }
            }
        }
    }

}
