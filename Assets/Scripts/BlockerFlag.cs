using UnityEngine;

public class BlockerFlag : MonoBehaviour
{
    public GameObject blocker;          // the vase that blocks the kitchen way
    public string flagId = "Kitchen";

    void Start()
    {
        // After Restart Day or Load, keep the way clear if it was already cleared
        if (WorldFlags.Has(flagId) && blocker != null) blocker.SetActive(false);
    }

    void Update()
    {
        if (WorldFlags.Has(flagId)) return;
        if (blocker == null || !blocker.activeInHierarchy) WorldFlags.Set(flagId);
    }
}
