using System.Collections.Generic;

public static class WorldFlags
{
    static readonly HashSet<string> flags = new HashSet<string>();

    public static bool Has(string id) => flags.Contains(id);

    public static void Set(string id)
    {
        if (flags.Add(id) && MetricsTracker.Instance != null)
            MetricsTracker.Instance.Event("World: " + id + " unlocked");
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        flags.Clear();
    }

    public static void ClearAll() => flags.Clear();
}