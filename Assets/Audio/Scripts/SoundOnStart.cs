using UnityEngine;

public class SoundOnStart : MonoBehaviour
{
    void Start()
    {
        GetComponent<SoundEmitter>().Play();
    }
}