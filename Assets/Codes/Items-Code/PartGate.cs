using UnityEngine; // Gives access to MonoBehaviour
using UnityEngine.InputSystem; // Gives access to the new Input System (Keyboard, Key)

[RequireComponent(typeof(MapPortal))] // This part must have a MapPortal
[RequireComponent(typeof(PartInfo))] // This part must have a PartInfo
public class PartGate : MonoBehaviour
{
    public Key interactKey = Key.E; // The key MapPortal uses to enter the maze

    public static event System.Action<int, int> Blocked; // Tells the UI that E was pressed too early (clicked, total)

    private MapPortal portal; // The MapPortal on this object
    private PartInfo info; // The PartInfo on this object
    private Grabbable grabbable; // The Grabbable on this object

    void Update() // Runs every frame
    {
        if (portal == null) portal = GetComponent<MapPortal>(); // Find MapPortal the first time
        if (info == null) info = GetComponent<PartInfo>(); // Find PartInfo the first time
        if (grabbable == null) grabbable = GetComponent<Grabbable>(); // Find Grabbable the first time

        bool locked = !info.IsFixed && info.ClickedCount < info.damages.Length; // Locked until every damage is clicked (never locked if fixed)

        if (portal.enabled == locked) portal.enabled = !locked; // Turn MapPortal off while locked, on when unlocked

        if (locked && grabbable.IsHeld && Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame) // E pressed too early while holding or inspecting
        {
            Blocked?.Invoke(info.ClickedCount, info.damages.Length); // Tell the UI to show the message
        }
    }
}