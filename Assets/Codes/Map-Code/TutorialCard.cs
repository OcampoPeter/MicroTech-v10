using UnityEngine; // Gives access to the TextArea attribute

[System.Serializable] // lets Unity show this class in the Inspector
public class TutorialCard
{
    public enum Target { None, Timer, Compass, Corruption, Objectives } // which HUD element the frame points at
    public enum Action { None, Move, WallClimb, WallRun } // what the player must do to finish a controls step

    public string title; // the big title
    [TextArea(2, 6)] public string body; // the big text
    public string reminder; // the small text shown while the player does the step
    public Target hudTarget; // the HUD element to frame (HUD cards only)
    public Action action; // the move to wait for (controls cards only)
}