using System.Collections; // lets us use IEnumerator
using UnityEngine; // Unity basics
using UnityEngine.SceneManagement; // lets us move the new model into the right scene

public class PartState : MonoBehaviour // goes on a broken PC part and changes it to the fixed model
{
    [Header("Filled in automatically from the object's name")] // Inspector title
    public string partId; // the unique id of this part

    void Awake() // runs as soon as the part appears
    {
        UseNameAsId(); // set the id before other scripts read it
    }

    void OnValidate() // runs in the editor when this script's values are checked
    {
        UseNameAsId(); // show the name in the Inspector
    }

    void UseNameAsId() // copies the object's name into the id
    {
        partId = gameObject.name.Replace("(Clone)", "").Trim(); // remove the "(Clone)" Unity adds to spawned copies
    }

    [Header("How hard this part's maze is (1 = easiest, 5 = hardest)")] // Inspector title
    [Range(1, 5)] public int difficulty = 1; // difficulty slider from 1 to 5

    [Header("The fixed model that replaces this broken part")] // Inspector title
    public GameObject fixedPrefab; // the prefab that appears after the part is fixed

    private bool swapped; // true once this part was replaced

    public bool IsFixed { get { return PartRepair.IsFixed(partId); } } // true if this part has been fixed

    void OnEnable() // runs when the part is switched on, at the start or later
    {
        StartCoroutine(ApplyNextFrame()); // check the part shortly after
    }

    IEnumerator ApplyNextFrame() // waits a moment before checking
    {
        yield return null; // wait one frame so the scene is ready
        Apply(); // change the model if the part is fixed
    }

    public void Apply() // changes the model when needed
    {
        if (swapped) return; // already replaced, do nothing
        if (!IsFixed) return; // still broken, keep this model
        if (fixedPrefab == null) return; // no fixed model was set

        SwapToFixed(); // replace this part with the fixed model
    }

    void SwapToFixed() // replaces the broken model with the fixed one
    {
        swapped = true; // make sure this happens only once

        GameObject fixedObj = Instantiate(fixedPrefab, transform.position, transform.rotation); // create the fixed model in the same spot
        fixedObj.name = fixedPrefab.name; // remove "(Clone)" from the name
        SceneManager.MoveGameObjectToScene(fixedObj, gameObject.scene); // keep it in the same scene as the old part

        PartState newState = fixedObj.GetComponent<PartState>(); // check if the new model also has this script
        if (newState != null) newState.fixedPrefab = null; // stop it from swapping again and again

        fixedObj.SetActive(true); // make sure the fixed model is switched on
        Debug.Log("Fixed model placed: " + fixedObj.name + " at " + fixedObj.transform.position); // show where it appeared

        gameObject.SetActive(false); // hide the broken part right away
        Destroy(gameObject); // remove the broken part
    }
}