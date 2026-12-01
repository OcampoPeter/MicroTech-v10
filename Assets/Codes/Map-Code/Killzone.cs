using UnityEngine; // Unity basics

public class KillZone : MonoBehaviour // goes on the player and sends them back after touching the void
{
    [Header("Where the player goes back to")] // Inspector title
    public Transform respawnPoint; // the spawn point, if empty the starting spot is used

    [Header("Layers that count as the void")] // Inspector title
    public LayerMask voidLayers; // pick the Void layer here

    [Header("Corruption added when you fall")] // Inspector title
    public float fallCorruption = 20f; // corruption added for each fall

    private CharacterController cc; // the player's character controller
    private PlayerMovement movement; // the player's movement script
    private Vector3 startPosition; // where the player started
    private bool needsRespawn; // true when the player has touched the void

    void Awake() // runs when the player is created
    {
        cc = GetComponent<CharacterController>(); // find the character controller
        movement = GetComponent<PlayerMovement>(); // find the movement script
        if (voidLayers.value == 0) voidLayers = LayerMask.GetMask("Void"); // use the Void layer if none was picked
    }

    void Start() // runs once at the start
    {
        startPosition = transform.position; // remember the starting spot
    }

    void OnTriggerEnter(Collider other) // runs when the player enters a trigger
    {
        CheckVoid(other.gameObject); // check if it is on the void layer
    }

    void OnControllerColliderHit(ControllerColliderHit hit) // runs when the moving player hits a solid collider
    {
        CheckVoid(hit.gameObject); // check if it is on the void layer
    }

    void CheckVoid(GameObject touched) // checks the layer of the touched object
    {
        if ((voidLayers.value & (1 << touched.layer)) != 0) // the object is on a void layer
            needsRespawn = true; // respawn at the end of this frame
    }

    void LateUpdate() // runs after the normal updates
    {
        if (!needsRespawn) return; // the void was not touched, do nothing
        needsRespawn = false; // handle this fall only once
        Respawn(); // send the player back
    }

    void Respawn() // moves the player back and counts the fall
    {
        Vector3 target = respawnPoint != null ? respawnPoint.position : startPosition; // choose where to go

        if (cc != null) cc.enabled = false; // switch off the controller so it does not block the teleport
        transform.position = target; // move the player
        if (cc != null) cc.enabled = true; // switch the controller back on

        if (movement != null) movement.ResetMotion(); // clear leftover speed

        if (ScoreSystem.Instance != null) // the maze has a score system
            ScoreSystem.Instance.RegisterFall(); // count the fall

        if (CorruptionSystem.Instance != null) // the maze has a corruption system
            CorruptionSystem.Instance.AddCorruption(fallCorruption); // add corruption

        PartPickup.OnPlayerDied(); // send the carried part back to its start

        Debug.Log("Touched the void, respawned."); // show a message in the Console
    }
}