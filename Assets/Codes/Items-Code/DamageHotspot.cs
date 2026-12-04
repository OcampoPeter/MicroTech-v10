using UnityEngine; // Gives access to MonoBehaviour, Camera, Gizmos

public class DamageHotspot : MonoBehaviour
{
    [Tooltip("0 = Fried, 1 = Bent, 2 = Missing parts")] // Hover text in the Inspector
    public int damageIndex; // Which damage this hotspot shows
    [Range(-1f, 1f)] // Slider in the Inspector
    public float facingLimit = 0.35f; // Higher = the side must face the camera more to show the circle

    public bool IsFacing(Camera cam) // True when this side of the part faces the camera
    {
        Vector3 toCamera = (cam.transform.position - transform.position).normalized; // Direction from this point to the camera
        return Vector3.Dot(transform.forward, toCamera) > facingLimit; // The blue arrow points at the camera enough
    }

    public bool TryGetScreenPoint(Camera cam, out Vector2 screen) // Gives the screen position of this point
    {
        Vector3 p = cam.WorldToScreenPoint(transform.position); // Convert the world position to screen pixels
        screen = new Vector2(p.x, p.y); // Keep only x and y
        return p.z > 0f; // True only if the point is in front of the camera
    }

    void OnDrawGizmos() // Draws a helper in the Scene view
    {
        Gizmos.color = Color.yellow; // Yellow helper color
        Gizmos.DrawWireSphere(transform.position, 0.03f); // Small circle where the hotspot is
        Gizmos.DrawRay(transform.position, transform.forward * 0.1f); // Line showing which way the side faces
    }
}