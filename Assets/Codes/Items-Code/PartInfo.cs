using UnityEngine; // Gives access to MonoBehaviour and TextArea

public class PartInfo : MonoBehaviour
{
    [Header("Left panel text")] // Title in the Inspector
    public string partName = "Part"; // The part name shown on the left panel
    [TextArea] public string whatItDoes; // What the part does
    [TextArea] public string whyItMatters; // Why the part matters
    [TextArea] public string funFact; // A fun fact about the part

    [Header("Damages (0 = Fried, 1 = Bent, 2 = Missing parts)")] // Title in the Inspector
    public DamageInfo[] damages = { new DamageInfo("Fried"), new DamageInfo("Bent"), new DamageInfo("Missing parts") }; // The 3 damages with default names

    public static PartInfo Current; // The part the player is holding right now (null if none)

    private Grabbable grabbable; // The Grabbable on this same object
    private PartState state; // The PartState on this same object (tells if it is fixed)
    private bool[] clicked; // Which damages were already clicked

    public bool IsFixed // True when this part is already fixed
    {
        get
        {
            if (state == null) state = GetComponent<PartState>(); // Find PartState the first time
            return state != null && state.IsFixed; // Fixed only if PartState exists and says so
        }
    }

    public int ClickedCount // How many damages were clicked so far
    {
        get
        {
            Ensure(); // Make sure the list exists
            int n = 0; // Counter
            foreach (bool b in clicked) if (b) n++; // Count every clicked damage
            return n; // Give the count back
        }
    }

    public bool IsClicked(int index) // Asks if one damage was clicked
    {
        Ensure(); // Make sure the list exists
        return index >= 0 && index < clicked.Length && clicked[index]; // True only for a valid clicked index
    }

    public void MarkClicked(int index) // Remembers that one damage was clicked
    {
        Ensure(); // Make sure the list exists
        if (index >= 0 && index < clicked.Length) clicked[index] = true; // Mark it as clicked
    }

    void Ensure() // Creates the clicked list if needed
    {
        if (clicked == null || clicked.Length != damages.Length) clicked = new bool[damages.Length]; // Make a list with one slot per damage
    }

    void Update() // Runs every frame
    {
        if (grabbable == null) grabbable = GetComponent<Grabbable>(); // Find the Grabbable the first time
        if (grabbable == null) return; // Stop if there is none

        if (grabbable.IsHeld) Current = this; // Held, so this is the current part
        else if (Current == this) Current = null; // Not held anymore, so clear it
    }

    void OnDisable() // Runs when this object is switched off (for example by MazeLoader)
    {
        if (Current == this) Current = null; // Clear it so the UI does not keep a switched off part
    }
}