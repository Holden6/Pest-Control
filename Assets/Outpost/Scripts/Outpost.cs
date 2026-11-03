using UnityEngine;

public class Outpost : MonoBehaviour
{
    public static Outpost instance;
    private void Awake()
    {
        instance = this;
    }
}
