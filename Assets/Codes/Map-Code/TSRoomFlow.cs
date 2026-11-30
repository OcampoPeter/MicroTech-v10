using System.Collections; // lets us use IEnumerator
using UnityEngine; // Unity basics
using UnityEngine.SceneManagement; // lets us keep parts in the TS room

public class TSRoomFlow : MonoBehaviour // controls what the chute delivers in the TS room
{
    [Header("References")] // Inspector title
    public DeliveryChute chute; // the chute that delivers items
    public PartCatalog catalog; // the list of parts
    public GameObject powerSupplyPrefab; // the broken power supply

    [Header("Parts after the power supply")] // Inspector title
    public GameObject ramPrefab; // the broken RAM
    public GameObject gpuPrefab; // the broken GPU (can be empty for now)
    public GameObject cpuPrefab; // the broken CPU

    [Header("Timing")] // Inspector title
    public float startDelay = 2f; // seconds to wait when the room starts
    public float gapBetweenPackages = 2f; // seconds to wait before each delivery

    [Header("After the main parts")] // Inspector title
    public bool deliverCatalogParts = true; // also send the other catalog parts

    [Header("Testing only")] // Inspector title
    public bool skipTutorial = false; // counts the power supply as already fixed

    public const string PowerSupplyId = "PowerSupply-Broken"; // the power supply must use this id

    private GameObject currentPackage; // the broken part that is in the game now
    private string currentId; // the id of that part

    void OnEnable() // runs when the TS room is switched on
    {
        StartCoroutine(Flow()); // start the delivery flow
    }

    void OnDisable() // runs when this script is switched off
    {
        StopAllCoroutines(); // stop the flow so it never runs twice
    }

    IEnumerator Flow() // keeps checking which part should be in the room
    {
        if (chute == null) // no chute set
        {
            Debug.LogError("TSRoomFlow: drag the chute object into the Chute slot."); // show an error
            yield break; // stop here
        }

        if (skipTutorial) PartRepair.MarkFixed(PowerSupplyId); // skip the tutorial for testing

        yield return new WaitForSeconds(startDelay); // wait when the room starts

        while (true) // keep checking while the room is on
        {
            string id; // the id of the part we need now
            GameObject prefab = NextPart(out id); // find the first part that is not fixed

            if (prefab != null && NeedsDelivery(id)) // that part is not in the game yet
            {
                yield return new WaitForSeconds(gapBetweenPackages); // wait before delivering
                prefab = NextPart(out id); // check again after waiting
                if (prefab != null && NeedsDelivery(id)) Send(id, prefab); // send it if still needed
            }

            yield return new WaitForSeconds(0.5f); // check again in half a second
        }
    }

    bool NeedsDelivery(string id) // checks if we must send this part
    {
        return currentId != id || currentPackage == null; // true if it is a new part or it is gone
    }

    void Send(string id, GameObject prefab) // sends one part down the chute
    {
        currentPackage = chute.Deliver(prefab); // spawn it and remember it
        currentId = id; // remember which part it is
        SceneManager.MoveGameObjectToScene(currentPackage, gameObject.scene); // keep it in the TS room
        TutorialProgress.Sent.Add(id); // record it for other scripts
    }

    GameObject NextPart(out string id) // finds the next broken part in order
    {
        GameObject power = powerSupplyPrefab; // use the power supply slot first

        if (power == null && catalog != null) // the slot is empty
        {
            PartEntry entry = catalog.Find(PowerSupplyId); // look in the catalog
            if (entry != null) power = entry.prefab; // use the catalog prefab
        }

        id = PowerSupplyId; // the first part is the power supply
        if (!PartRepair.IsFixed(id)) return power; // it must be fixed before anything else

        GameObject[] mainParts = { ramPrefab, gpuPrefab, cpuPrefab }; // main parts in order

        foreach (GameObject part in mainParts) // check them one by one
        {
            if (part == null) continue; // skip an empty slot
            id = part.name; // the id is the prefab's name
            if (!PartRepair.IsFixed(id)) return part; // this is the next part
        }

        TutorialProgress.PcDelivered = true; // the main parts are done

        if (deliverCatalogParts && catalog != null) // send the other parts too
        {
            foreach (PartEntry p in catalog.parts) // check each catalog row
            {
                if (p.prefab == null || p.partId == PowerSupplyId) continue; // skip empty rows and the power supply
                id = p.partId; // get this row's id
                if (!PartRepair.IsFixed(id)) return p.prefab; // this is the next part
            }
        }

        TutorialProgress.PartsDelivered = true; // there is nothing left to send
        id = null; // no part id
        return null; // no part to send
    }
}