using System.Collections.Generic; // lets us use lists and dictionaries
using UnityEngine; // Unity basics
using UnityEngine.SceneManagement; // lets us know when a scene loads

public class RunScores : MonoBehaviour // keeps the scores while the game is running
{
    public static RunScores Instance; // lets other scripts reach this score keeper

    [Header("Scene name of the Main Menu (exactly as in Build Profiles)")] // Inspector title
    public string mainMenuSceneName = "Main Menu"; // loading this scene starts a new run

    [Header("This part's score is not stored")] // Inspector title
    public string tutorialPartId = "PowerSupply-Broken"; // the tutorial part id

    private readonly Dictionary<string, int> mazeScores = new Dictionary<string, int>(); // one score per part id
    private readonly List<int> runs = new List<int>(); // totals of the finished runs

    public int HighScore { get; private set; } // the best total so far
    public IReadOnlyList<int> Runs { get { return runs; } } // lets other scripts read the run totals

    public int Total // all maze scores added together
    {
        get // runs when another script reads Total
        {
            int sum = 0; // start at zero
            foreach (KeyValuePair<string, int> pair in mazeScores) sum += pair.Value; // add each stored score
            return sum; // give back the total
        }
    }

    void Awake() // runs when this object is created
    {
        if (Instance != null && Instance != this) // a score keeper already exists
        {
            Destroy(gameObject); // remove this extra one
            return; // stop here
        }
        Instance = this; // remember this score keeper
        DontDestroyOnLoad(gameObject); // keep it when the scene changes
        SceneManager.sceneLoaded += OnSceneLoaded; // start listening for scene loads
    }

    void OnDestroy() // runs when this object is removed
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded; // stop listening for scene loads
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) // runs after a scene loads
    {
        if (mode == LoadSceneMode.Single && scene.name == mainMenuSceneName) // we are back at the Main Menu
            NewRun(); // clear the maze scores
    }

    string Key(string partId) // makes ids match even with different capital letters
    {
        return string.IsNullOrEmpty(partId) ? "" : partId.Trim().ToUpperInvariant(); // trim end spaces and use capitals
    }

    public void NewRun() // starts a new run
    {
        mazeScores.Clear(); // remove all maze scores
    }

    public void SetScore(string partId, int score) // saves the score of one part
    {
        if (Key(partId) == Key(tutorialPartId)) return; // do not store the tutorial score
        mazeScores[Key(partId)] = score; // save or replace this part's score
        Debug.Log("Score saved for '" + partId + "': " + score); // show the id and score in the Console
    }

    public bool HasScore(string partId) // checks if a part has a score
    {
        return mazeScores.ContainsKey(Key(partId)); // true if a score is stored
    }

    public int GetScore(string partId) // reads the score of one part
    {
        int value; // holds the score we find
        return mazeScores.TryGetValue(Key(partId), out value) ? value : 0; // give the score, or 0 if none
    }

    public bool FinishRun() // ends the run and checks for a new high score
    {
        int total = Total; // get this run's total
        runs.Add(total); // remember this run
        if (total > HighScore) // this run beat the high score
        {
            HighScore = total; // save the new high score
            return true; // it is a new high score
        }
        return false; // it is not a new high score
    }
}