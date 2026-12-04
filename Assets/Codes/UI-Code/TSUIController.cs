using UnityEngine; // Gives access to MonoBehaviour, Camera, Physics
using UnityEngine.UI; // Gives access to Image
using UnityEngine.InputSystem; // Gives access to the new Input System (Mouse)
using TMPro; // Gives access to TMP_Text

public class TSUIController : MonoBehaviour
{
    [Header("References")] // Title in the Inspector
    public ItemGrabber grabber; // The player's ItemGrabber (leave empty to find it automatically)

    [Header("Left panel (part info)")] // Title in the Inspector
    public GameObject leftPanel; // The whole left panel
    public TMP_Text leftTitle; // Part name text
    public TMP_Text leftBody; // What it does, why it matters, fun fact text

    [Header("Right panel (damage info)")] // Title in the Inspector
    public GameObject rightPanel; // The whole right panel
    public TMP_Text rightTitle; // Damage name text
    public TMP_Text rightBody; // Cause and how to avoid text
    public RectTransform closeButton; // The X image on the right panel

    [Header("Circles (3 images: Fried, Bent, Missing parts)")] // Title in the Inspector
    public Image[] circles; // The 3 circle images, in the same order as the damage index
    public Color circleColor = Color.white; // Color of a circle not clicked yet
    public Color clickedColor = new Color(0.4f, 1f, 0.4f, 1f); // Color of a circle already clicked
    public float clickMaxMove = 8f; // Max mouse movement (pixels) for a press to count as a click

    [Header("Hint text")] // Title in the Inspector
    public TMP_Text hintText; // The hint line on screen
    public string holdHint = "Q Inspect | E Enter maze"; // Hint while holding a broken part
    public string holdFixedHint = "Q Inspect"; // Hint while holding a fixed part
    public string inspectHint = "Drag Rotate | Wheel Zoom | Click circle: see damage | Q Close"; // Hint while inspecting a broken part
    public string inspectFixedHint = "Drag Rotate | Wheel Zoom | Q Close"; // Hint while inspecting a fixed part

    [Header("Other texts")] // Title in the Inspector
    public GameObject pickupPrompt; // The "Press F to Pickup" text object
    public TMP_Text gateMessage; // The message shown when E is pressed too early
    public float messageSeconds = 2f; // How long the gate message stays
    public GameObject hintPanel; // The panel (frame) around the hint text
    public GameObject gatePanel; // The panel (frame) around the gate message
    public Color headingColor = new Color(1f, 0.82f, 0.3f, 1f); // Color of the small headings on both panels (gold by default)

    private const int NoTarget = -2; // Means the mouse is not on anything
    private const int CloseTarget = -1; // Means the mouse is on the X button

    private Camera cam; // The player's camera
    private PartInfo shownPart; // The part whose text is on the left panel
    private DamageHotspot[] hotspots; // The 3 hotspots of the shown part
    private int openIndex = -1; // Which damage the right panel shows (-1 = none)
    private int pressedTarget = NoTarget; // What the mouse was on when the button went down
    private float dragDistance; // How far the mouse moved while the button was down
    private float messageTimer; // Time left for the gate message

    void OnEnable() // Runs when the UI is switched on (also after MazeLoader brings it back)
    {
        PartGate.Blocked += OnBlocked; // Listen for "E pressed too early"
        shownPart = null; // Force the left panel to refresh
        openIndex = -1; // Nothing open on the right
        pressedTarget = NoTarget; // Forget any old press
        messageTimer = 0f; // No message showing
        leftPanel.SetActive(false); // Hide the left panel
        rightPanel.SetActive(false); // Hide the right panel
        gatePanel.SetActive(false); // Hide the gate message panel
        hintPanel.SetActive(false); // Hide the hint panel
        pickupPrompt.SetActive(false); // Hide the pickup prompt
        foreach (Image c in circles) c.gameObject.SetActive(false); // Hide every circle
    }

    void OnDisable() // Runs when the UI is switched off
    {
        PartGate.Blocked -= OnBlocked; // Stop listening
    }

    void Update() // Runs every frame
    {
        if (grabber == null) grabber = FindFirstObjectByType<ItemGrabber>(); // Find the ItemGrabber if it was not assigned
        if (grabber == null || Mouse.current == null) return; // Stop if there is no player or mouse
        cam = grabber.cam; // Use the same camera as ItemGrabber
        if (cam == null) return; // Stop until the camera is ready

        PartInfo part = PartInfo.Current; // The part being held (null if none)
        bool holding = part != null; // True when holding a part
        bool inspecting = holding && InspectMode.Active; // True when inspecting that part
        bool showCircles = inspecting && !part.IsFixed; // Circles only for a broken part

        UpdateLeftPanel(part); // Left panel
        UpdateHint(part, inspecting); // Hint line
        pickupPrompt.SetActive(!holding && LookingAtItem()); // "Press F to Pickup"
        UpdateCircles(part, showCircles); // Circle positions and right panel auto close
        UpdateClicks(part, showCircles); // Click detection
        UpdateMessage(); // Gate message timer
    }

    void UpdateLeftPanel(PartInfo part) // Shows the left panel while holding a part
    {
        leftPanel.SetActive(part != null); // Visible only while holding
        if (part == shownPart) return; // Same part as before, nothing to refresh
        shownPart = part; // Remember the new part
        CloseRight(); // A different part means the old damage panel must close
        if (part == null) { hotspots = null; return; } // Nothing held, so no hotspots
        leftTitle.text = part.partName; // Show the part name
        leftBody.text = Heading("What it does") + part.whatItDoes + "\n\n" + Heading("Why it matters") + part.whyItMatters + "\n\n" + Heading("Fun fact") + part.funFact; // Show the three texts with colored headings
        hotspots = part.GetComponentsInChildren<DamageHotspot>(); // Find the hotspots of this part
    }

    void UpdateHint(PartInfo part, bool inspecting) // Shows the right hint line
    {
        hintPanel.SetActive(part != null); // Visible only while holding
        if (part == null) return; // Nothing more to do
        if (inspecting) hintText.text = part.IsFixed ? inspectFixedHint : inspectHint; // Inspecting hint
        else hintText.text = part.IsFixed ? holdFixedHint : holdHint; // Holding hint
    }

    void UpdateCircles(PartInfo part, bool show) // Moves the circles onto the part
    {
        foreach (Image c in circles) c.gameObject.SetActive(false); // Hide all circles first
        if (!show || hotspots == null) { CloseRight(); return; } // Not inspecting a broken part, so close the right panel too

        bool openStillFacing = false; // Will become true if the open damage still faces the camera
        foreach (DamageHotspot h in hotspots) // Go through each hotspot
        {
            if (h.damageIndex < 0 || h.damageIndex >= circles.Length) continue; // Skip a wrong index
            Vector2 screen = Vector2.zero; // Screen position of the hotspot
            if (!h.IsFacing(cam) || !h.TryGetScreenPoint(cam, out screen)) continue; // Skip if it does not face the camera
            Image c = circles[h.damageIndex]; // The circle for this damage
            c.gameObject.SetActive(true); // Show it
            c.rectTransform.position = screen; // Put it on the hotspot
            c.color = part.IsClicked(h.damageIndex) ? clickedColor : circleColor; // Color it by clicked or not
            if (h.damageIndex == openIndex) openStillFacing = true; // The open damage is still visible
        }

        if (openIndex >= 0 && !openStillFacing) CloseRight(); // Close the right panel when its circle turned away
    }

    void UpdateClicks(PartInfo part, bool show) // Detects a real click (not a drag)
    {
        if (!show) { pressedTarget = NoTarget; return; } // Circles are hidden, so no clicks
        Mouse mouse = Mouse.current; // Shortcut to the mouse

        if (mouse.leftButton.wasPressedThisFrame) // Button went down
        {
            pressedTarget = TargetAt(mouse.position.ReadValue()); // Remember what is under the mouse
            dragDistance = 0f; // Start measuring movement
        }

        if (mouse.leftButton.isPressed) dragDistance += mouse.delta.ReadValue().magnitude; // Add the mouse movement while pressed

        if (mouse.leftButton.wasReleasedThisFrame) // Button went up
        {
            bool barelyMoved = dragDistance <= clickMaxMove; // True if the mouse barely moved
            if (pressedTarget != NoTarget && barelyMoved && TargetAt(mouse.position.ReadValue()) == pressedTarget) Click(part, pressedTarget); // Same target and no drag, so it is a click
            pressedTarget = NoTarget; // Reset
        }
    }

    int TargetAt(Vector2 pos) // Tells what is under a screen position
    {
        if (rightPanel.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(closeButton, pos, null)) return CloseTarget; // On the X button
        for (int i = 0; i < circles.Length; i++) // Check each circle
        {
            if (circles[i].gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(circles[i].rectTransform, pos, null)) return i; // On a visible circle
        }
        return NoTarget; // On nothing
    }

    void Click(PartInfo part, int target) // Handles a click on the X or a circle
    {
        if (target == CloseTarget) { CloseRight(); return; } // X closes the right panel
        if (target < 0 || target >= part.damages.Length) return; // Safety check
        part.MarkClicked(target); // Count this damage as seen
        DamageInfo d = part.damages[target]; // The damage info to show
        rightTitle.text = d.damageName; // Show the damage name
        rightBody.text = Heading("What causes it") + d.cause + "\n\n" + Heading("How to avoid it") + d.avoid; // Show cause and how to avoid with colored headings
        rightPanel.SetActive(true); // Show the right panel (replaces any damage shown before)
        openIndex = target; // Remember which damage is open
    }

    string Heading(string label) // Makes a bold, colored heading line
    {
        return "<b><color=#" + ColorUtility.ToHtmlStringRGB(headingColor) + ">" + label + "</color></b>\n"; // Wrap the label in bold and color tags
    }

    void CloseRight() // Closes the right panel
    {
        rightPanel.SetActive(false); // Hide it
        openIndex = -1; // Nothing is open now
    }

    bool LookingAtItem() // Same ray logic as ItemGrabber.TryPickUp
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward); // Ray from the camera going forward
        RaycastHit[] hits = Physics.RaycastAll(ray, grabber.pickupRange + 10f); // Everything the ray hits
        System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance)); // Nearest first

        foreach (RaycastHit hit in hits) // Go through each hit
        {
            if (hit.collider.transform.IsChildOf(grabber.transform)) continue; // Skip the player
            Grabbable item = hit.collider.GetComponentInParent<Grabbable>(); // Look for a Grabbable
            if (item == null) return false; // Something solid is in the way
            return Vector3.Distance(grabber.transform.position, item.transform.position) <= grabber.pickupRange; // True if close enough
        }
        return false; // Nothing hit
    }

    void OnBlocked(int clicked, int total) // Called when E was pressed too early
    {
        gateMessage.text = "Inspect all " + total + " damages first (" + clicked + "/" + total + ")"; // Build the message
        gatePanel.SetActive(true); // Show it
        messageTimer = messageSeconds; // Start the timer
    }

    void UpdateMessage() // Hides the gate message after a few seconds
    {
        if (messageTimer <= 0f) return; // No message showing
        messageTimer -= Time.unscaledDeltaTime; // Count down
        if (messageTimer <= 0f) gatePanel.SetActive(false); // Time is up, hide it
    }
}