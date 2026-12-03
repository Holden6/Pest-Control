using UnityEngine;

public class Mousehole : MonoBehaviour
{
    public bool isTP = false;
    public Vector3 dest_offset = Vector3.zero;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isTP)
            {
                CharacterController controller = other.GetComponent<CharacterController>();

                if (controller != null)
                {
                    // Disable briefly so it doesn't overwrite the new position
                    controller.enabled = false;
                    other.transform.position += dest_offset;
                    controller.enabled = true;
                }
                else
                {
                    // Standard movement for Rigidbody or Transform-based players
                    other.transform.position += dest_offset;
                }
            }
        }
    }

}
