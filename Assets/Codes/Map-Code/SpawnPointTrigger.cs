using UnityEngine; // Unity basics

[RequireComponent(typeof(Collider))] // this object needs a collider
public class SpawnPointTrigger : MonoBehaviour // goes on a spawn point and makes it the new respawn spot when the player touches it
{
    [Tooltip("Where the player comes back to. Leave empty to use this object.")] // hint in the Inspector
    public Transform respawnSpot; // the exact spot the player returns to

    void Reset() // runs when the script is first added
    {
        GetComponent<Collider>().isTrigger = true; // make the collider a trigger
    }

    void OnTriggerEnter(Collider other) // runs when something enters the trigger
    {
        KillZone killZone = other.GetComponentInParent<KillZone>(); // look for the player's KillZone
        if (killZone == null) return; // not the player, so do nothing

        Transform spot = respawnSpot != null ? respawnSpot : transform; // choose the spot to return to
        if (killZone.respawnPoint == spot) return; // this is already the current spawn point

        killZone.respawnPoint = spot; // make this the new respawn spot, replacing the old one
        Debug.Log("Spawn point set: " + spot.name); // show a message in the Console
    }
}   