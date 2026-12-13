using UnityEngine;

// Holds the patrol points. It simply collects its own child objects,
// so you can add or move waypoints in the Scene view without editing code.
public class WaypointPath : MonoBehaviour
{
    private Transform[] points;

    public int Count => points != null ? points.Length : 0;

    void Awake()
    {
        points = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
            points[i] = transform.GetChild(i);
    }

    public Transform GetPoint(int index)
    {
        return points[index % points.Length]; // % makes the list loop back to 0
    }

    // Draw the route in the Scene view (always visible, not just when selected)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform a = transform.GetChild(i);
            Transform b = transform.GetChild((i + 1) % transform.childCount);
            Gizmos.DrawSphere(a.position + Vector3.up * 0.2f, 0.25f);
            Gizmos.DrawLine(a.position + Vector3.up * 0.2f, b.position + Vector3.up * 0.2f);
        }
    }
}