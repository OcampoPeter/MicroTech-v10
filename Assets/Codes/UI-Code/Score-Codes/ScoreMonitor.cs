using UnityEngine; // Unity basics
using TMPro; // lets us use TextMeshPro

public class ScoreMonitors : MonoBehaviour // shows the scores on the two TS room screens
{
    [Header("Monitor texts (drag them here)")] // Inspector title
    public TMP_Text playerScoreText; // Monitor 1: the score of each maze and the total
    public TMP_Text highScoreText; // Monitor 2: the high score

    [Header("Part ids, must match the Part Id of each PC part")] // Inspector title
    public string[] partIds = { "RAM-BurntBentMiss", "GPU-BurnBentMiss", "CPUCHIP-BurntBentMiss" }; // the full ids, one per maze

    [Header("Short names shown on Monitor 1, same order as the ids")] // Inspector title
    public string[] partNames = { "RAM", "GPU", "CPU" }; // the names the player reads

    void OnEnable() // runs every time this object is switched on
    {
        Refresh(); // update both screens
    }

    void Start() // runs once, after the objects in the first scene have woken up
    {
        Refresh(); // update again in case the score keeper was not ready yet
    }

    public void Refresh() // updates both screens
    {
        RunScores rs = RunScores.Instance; // get the score keeper
        if (rs == null) return; // no score keeper, do nothing

        if (playerScoreText != null) // Monitor 1 is assigned
        {
            string text = ""; // the text we will build
            for (int i = 0; i < partIds.Length; i++) // go through each part
            {
                string label = i < partNames.Length ? partNames[i] : partIds[i]; // use the short name if there is one
                string score = rs.HasScore(partIds[i]) ? rs.GetScore(partIds[i]).ToString() : "---"; // dashes if not finished
                text += label + ":  " + score + "\n"; // add one line for this part
            }
            text += "TOTAL:  " + rs.Total.ToString(); // add the total at the end
            playerScoreText.text = text; // show it on Monitor 1
        }

        if (highScoreText != null) // Monitor 2 is assigned
            highScoreText.text = "HIGH SCORE\n" + rs.HighScore.ToString(); // show the high score on Monitor 2
    }
}