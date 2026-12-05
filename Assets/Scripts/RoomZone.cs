using System.Collections.Generic;
using UnityEngine;

public class RoomZone : MonoBehaviour
{
    public string roomName = "Living Room";
    public bool dayTimerRuns = true;
    public Vector3 size = new Vector3(20f, 10f, 20f);

    static readonly List<RoomZone> zones = new List<RoomZone>();

    void OnEnable() { zones.Add(this); }
    void OnDisable() { zones.Remove(this); }

    public bool Contains(Vector3 point)
    {
        Vector3 d = point - transform.position;
        return Mathf.Abs(d.x) <= size.x / 2f
            && Mathf.Abs(d.y) <= size.y / 2f
            && Mathf.Abs(d.z) <= size.z / 2f;
    }

    public static RoomZone At(Vector3 point)
    {
        foreach (var zone in zones)
            if (zone.Contains(point)) return zone;
        return null;
    }

    // Shows the zone in the Scene view: orange = timer runs, green = timer paused
    void OnDrawGizmos()
    {
        Color c = dayTimerRuns ? new Color(1f, 0.6f, 0f) : new Color(0.2f, 1f, 0.3f);
        Gizmos.color = new Color(c.r, c.g, c.b, 0.15f);
        Gizmos.DrawCube(transform.position, size);
        Gizmos.color = c;
        Gizmos.DrawWireCube(transform.position, size);
    }
}