using System.Collections; // lets us use IEnumerator
using System.Collections.Generic; // lets us use List
using UnityEngine; // Unity basics
using UnityEngine.UI; // lets us use Image
using UnityEngine.InputSystem; // lets us use the new Input System (Keyboard)
using TMPro; // lets us use TextMeshPro

public class MazeTutorial : MonoBehaviour // the tutorial: HUD tour first, then the controls steps
{
    [Header("Tutorial UI (drag these from TutorialCanvas)")] // Inspector title
    public Canvas tutorialCanvas; // the TutorialCanvas
    public Image dimmer; // the DimmerPanel
    public GameObject bigCard; // the BigCard
    public TMP_Text titleText; // the Title text
    public TMP_Text bodyText; // the Body text
    public RectTransform highlightFrame; // the HighlightFrame
    public GameObject reminderPanel; // the ReminderPanel
    public TMP_Text reminderText; // the ReminderText

    [Header("HUD elements (leave empty, they are found automatically)")] // Inspector title
    public RectTransform timerRect; // the timer text
    public RectTransform compassRect; // the compass bar
    public RectTransform corruptionRect; // the corruption text
    public RectTransform objectivesRect; // the objectives panel

    [Header("Settings")] // Inspector title
    [Tooltip("Tick while testing. Untick for the real game so it only shows the first time.")] // hint in the Inspector
    public bool showEveryTime = true; // true = show the tutorial every time
    public float startDelay = 1f; // seconds to wait before the first card
    public float doneDelay = 1.5f; // seconds the DONE text stays before the next card
    public bool freezeCameraLook = true; // true = the mouse look is frozen while a card is open
    [Range(0f, 1f)] public float dimAlphaHud = 0.45f; // how dark the screen is on the HUD cards
    [Range(0f, 1f)] public float dimAlphaCard = 0.65f; // how dark the screen is on the controls cards
    public float highlightPadding = 12f; // extra space around the framed HUD element
    public string doneText = "DONE"; // the words shown when a step is finished
    public Color reminderColor = Color.white; // color of the small reminder
    public Color doneColor = new Color(0.2f, 1f, 0.4f); // color of the DONE text

    [Header("HUD tour cards (edit the text here)")] // Inspector title
    public List<TutorialCard> hudCards = new List<TutorialCard> // the HUD cards in order
    {
        new TutorialCard { title = "Timer", body = "Starts when you make your first move. Hazards add seconds to it.", hudTarget = TutorialCard.Target.Timer }, // timer card
        new TutorialCard { title = "Compass", body = "Shows where your tasks are. Orange: bent platform. Dark blue: missing platform. Light blue: a loose part to carry to the missing platform. Yellow: Fried platform. Green: the exit, once every task is done. The number is the distance.", hudTarget = TutorialCard.Target.Compass }, // compass card
        new TutorialCard { title = "Corruption", body = "Stepping into a hazard adds 5%. Falling into the void adds 15%. At 100% the game crashes.", hudTarget = TutorialCard.Target.Corruption }, // corruption card
        new TutorialCard { title = "Objectives", body = "Fix every Bent, Missing and Fried task. Bent: jump on the platform. Fried: jump to the platform that lights up first. Missing: carry the loose part to the missing platform. When all are DONE, find the exit.", hudTarget = TutorialCard.Target.Objectives } // objectives card
    };

    [Header("Controls cards (edit the text here)")] // Inspector title
    public List<TutorialCard> controlCards = new List<TutorialCard> // the controls cards in order
    {
        new TutorialCard { title = "Move", body = "WASD: Move. Space: Jump.", reminder = "WASD: Move", action = TutorialCard.Action.Move }, // move card
        new TutorialCard { title = "Wall Climb", body = "In the air beside a wall, hold W and press Space to grab it. Hold Space to hang. Let go and tap Space again quickly to climb. You get 2 climbs until you land.", reminder = "Wall climb: W + Space at a wall, then tap Space", action = TutorialCard.Action.WallClimb }, // wall climb card
        new TutorialCard { title = "Wall Run", body = "Jump at a wall, then hold W + A or D toward it to run along the wall. Press Space to jump off.", reminder = "Wall run: W + A or D at a wall", action = TutorialCard.Action.WallRun } // wall run card
    };

    private const string SavedKey = "MazeTutorialDone"; // the name used to save that the tutorial was seen

    private PlayerMovement movement; // the player's movement script
    private PlayerWallRun wallRun; // the player's wall run script
    private PlayerWallClimb wallClimb; // the player's wall climb script
    private readonly List<Behaviour> frozenLook = new List<Behaviour>(); // the mouse look scripts we switched off
    private readonly Vector3[] corners = new Vector3[4]; // the four corners of a UI element
    private float savedTimeScale = 1f; // the time scale before we paused
    private bool paused; // true while we hold the game paused

    void Start() // runs once when the scene starts
    {
        HideAll(); // hide every tutorial object
        if (!showEveryTime && PlayerPrefs.GetInt(SavedKey, 0) == 1) return; // the tutorial was seen before, so stop here
        StartCoroutine(RunTutorial()); // start the tutorial
    }

    void HideAll() // hides every tutorial object
    {
        dimmer.gameObject.SetActive(false); // hide the dimmer
        bigCard.SetActive(false); // hide the big card
        highlightFrame.gameObject.SetActive(false); // hide the highlight frame
        reminderPanel.SetActive(false); // hide the small reminder
    }

    IEnumerator RunTutorial() // the whole tutorial, one step after another
    {
        while (LoadingScreen.IsLoading) yield return null; // wait until the loading screen is gone
        yield return new WaitForSecondsRealtime(startDelay); // wait a moment so the HUD is ready

        movement = FindFirstObjectByType<PlayerMovement>(); // find the player
        if (movement != null) // if the player exists
        {
            wallRun = movement.GetComponent<PlayerWallRun>(); // find the wall run script
            wallClimb = movement.GetComponent<PlayerWallClimb>(); // find the wall climb script
        }

        if (RunTimer.Instance != null) RunTimer.Instance.Paused = true; // freeze the run timer during the tutorial

        foreach (TutorialCard card in hudCards) // go through each HUD card
            yield return ShowBigCard(card, dimAlphaHud, FindHudRect(card.hudTarget)); // show it and wait for Enter

        foreach (TutorialCard card in controlCards) // go through each controls card
        {
            yield return ShowBigCard(card, dimAlphaCard, null); // show the big card and wait for Enter
            yield return DoControlStep(card); // wait until the player does the move
        }

        if (RunTimer.Instance != null) RunTimer.Instance.Paused = false; // let the run timer count again
        PlayerPrefs.SetInt(SavedKey, 1); // remember that the tutorial was seen
        PlayerPrefs.Save(); // write it to disk
    }

    IEnumerator ShowBigCard(TutorialCard card, float dimAlpha, RectTransform target) // shows one big card with the game paused
    {
        Pause(true); // pause the game
        titleText.text = card.title; // set the title
        bodyText.text = card.body; // set the text
        Color c = dimmer.color; // get the dimmer color
        c.a = dimAlpha; // set how dark it is
        dimmer.color = c; // apply it
        dimmer.gameObject.SetActive(true); // show the dimmer
        bigCard.SetActive(true); // show the big card
        reminderPanel.SetActive(false); // hide the small reminder
        PlaceHighlight(target); // frame the HUD element, if there is one

        yield return null; // wait one frame so the last Enter press is not read again
        while (!EnterPressed()) yield return null; // wait until the player presses Enter

        bigCard.SetActive(false); // hide the big card
        dimmer.gameObject.SetActive(false); // hide the dimmer
        highlightFrame.gameObject.SetActive(false); // hide the highlight frame
        Pause(false); // let the game run again
    }

    IEnumerator DoControlStep(TutorialCard card) // shows the small reminder until the player does the move
    {
        if (!CanCheck(card.action)) // the script we need to check this move is missing
        {
            Debug.LogWarning("[MazeTutorial] Cannot check the step '" + card.title + "' (a player script is missing), so it was skipped."); // tell the developer
            yield break; // skip this step
        }

        reminderText.text = card.reminder; // show the small text
        reminderText.color = reminderColor; // use the normal color
        reminderPanel.SetActive(true); // show the small reminder

        while (!IsDone(card.action)) yield return null; // wait until the player does the move

        reminderText.text = doneText; // show that it is finished
        reminderText.color = doneColor; // make it green
        yield return new WaitForSecondsRealtime(doneDelay); // keep it on screen for a moment
        reminderPanel.SetActive(false); // hide the small reminder
    }

    bool CanCheck(TutorialCard.Action action) // true if we can check this move
    {
        if (action == TutorialCard.Action.Move) return movement != null; // we need the movement script
        if (action == TutorialCard.Action.WallClimb) return wallClimb != null; // we need the wall climb script
        if (action == TutorialCard.Action.WallRun) return wallRun != null; // we need the wall run script
        return true; // nothing to check
    }

    bool IsDone(TutorialCard.Action action) // true when the player did the move
    {
        if (action == TutorialCard.Action.Move) return movement.HorizontalSpeed > 1f; // the player is really moving
        if (action == TutorialCard.Action.WallClimb) return wallClimb.JumpsLeft < wallClimb.maxJumps; // a climb jump was used
        if (action == TutorialCard.Action.WallRun) return wallRun.IsWallRunning; // the player is wall running
        return true; // nothing to wait for
    }

    bool EnterPressed() // true on the frame Enter is pressed
    {
        Keyboard k = Keyboard.current; // the keyboard
        return k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame); // Enter or numpad Enter
    }

    void Pause(bool on) // pauses or resumes the game
    {
        paused = on; // remember if we hold the pause
        if (on) // pausing
        {
            if (Time.timeScale > 0f) savedTimeScale = Time.timeScale; // remember the normal speed
            Time.timeScale = 0f; // stop the game time
        }
        else // resuming
        {
            Time.timeScale = savedTimeScale; // go back to the normal speed
        }
        FreezeLook(on); // freeze or free the mouse look
    }

    void FreezeLook(bool freeze) // switches the camera mouse look off or back on
    {
        if (!freezeCameraLook) return; // this is turned off in the Inspector
        if (freeze) // freezing
        {
            foreach (Unity.Cinemachine.CinemachineInputAxisController c in FindObjectsByType<Unity.Cinemachine.CinemachineInputAxisController>(FindObjectsSortMode.None)) // every mouse look script
            {
                if (!c.enabled) continue; // it was already off, so leave it alone
                c.enabled = false; // switch it off
                frozenLook.Add(c); // remember to switch it back on
            }
        }
        else // freeing
        {
            foreach (Behaviour b in frozenLook) if (b != null) b.enabled = true; // switch back on only what we switched off
            frozenLook.Clear(); // forget the list
        }
    }

    RectTransform FindHudRect(TutorialCard.Target target) // finds the HUD element to frame
    {
        if (target == TutorialCard.Target.Timer) // the timer
        {
            if (timerRect == null && RunTimer.Instance != null && RunTimer.Instance.timerText != null) timerRect = RunTimer.Instance.timerText.rectTransform; // find it
            return timerRect; // give it back
        }
        if (target == TutorialCard.Target.Compass) // the compass
        {
            if (compassRect == null) // not found yet
            {
                GameObject g = GameObject.Find("ObjectiveCompass"); // the compass builds an object with this name
                if (g != null) compassRect = g.GetComponent<RectTransform>(); // use it
            }
            return compassRect; // give it back
        }
        if (target == TutorialCard.Target.Corruption) // the corruption text
        {
            if (corruptionRect == null && CorruptionSystem.Instance != null && CorruptionSystem.Instance.corruptionText != null) corruptionRect = CorruptionSystem.Instance.corruptionText.rectTransform; // find it
            return corruptionRect; // give it back
        }
        if (target == TutorialCard.Target.Objectives) // the objectives panel
        {
            if (objectivesRect == null && ObjectivesUI.Instance != null) // not found yet
            {
                GameObject p = ObjectivesUI.Instance.panel != null ? ObjectivesUI.Instance.panel : ObjectivesUI.Instance.gameObject; // the panel or the object with the script
                objectivesRect = p.GetComponent<RectTransform>(); // use its RectTransform
            }
            return objectivesRect; // give it back
        }
        return null; // no element to frame
    }

    void PlaceHighlight(RectTransform target) // puts the highlight frame around a HUD element
    {
        if (target == null) { highlightFrame.gameObject.SetActive(false); return; } // nothing to frame
        target.GetWorldCorners(corners); // get the four corners in screen pixels
        Vector2 min = corners[0]; // bottom left corner
        Vector2 max = corners[2]; // top right corner
        Vector2 center = (min + max) * 0.5f; // the middle of the element
        Vector2 size = max - min; // the size of the element in pixels

        RectTransform canvasRect = (RectTransform)tutorialCanvas.transform; // the tutorial canvas
        Vector2 local; // the position inside the canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, center, null, out local); // turn the screen position into a canvas position

        highlightFrame.anchorMin = new Vector2(0.5f, 0.5f); // anchor to the middle
        highlightFrame.anchorMax = new Vector2(0.5f, 0.5f); // anchor to the middle
        highlightFrame.pivot = new Vector2(0.5f, 0.5f); // pivot in the middle
        highlightFrame.anchoredPosition = local; // move the frame onto the element
        highlightFrame.sizeDelta = size / tutorialCanvas.scaleFactor + Vector2.one * highlightPadding * 2f; // size the frame with some extra space
        highlightFrame.gameObject.SetActive(true); // show the frame
    }

    [ContextMenu("Reset saved tutorial")] // adds a menu item to the script's three dots menu
    void ResetSaved() // forgets that the tutorial was seen
    {
        PlayerPrefs.DeleteKey(SavedKey); // delete the saved value
        Debug.Log("[MazeTutorial] Saved tutorial state cleared."); // show a message in the Console
    }

    void OnDestroy() // runs when this object is destroyed
    {
        if (paused) Pause(false); // never leave the game paused
        if (RunTimer.Instance != null) RunTimer.Instance.Paused = false; // never leave the timer frozen
    }
}