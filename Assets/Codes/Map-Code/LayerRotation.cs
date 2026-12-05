using UnityEngine; // gives access to Unity features

// Rotates ONLY this object while it is on the chosen layer.
public class LayerRotation : MonoBehaviour
{
    public string gpuLayerName = "Bent"; // layer that triggers the rotation
    public Vector3 gpuRotationOffset;    // extra rotation, set in Inspector

    Quaternion originalRotation; // rotation before Play

    void Awake() // runs once when the object loads
    {
        originalRotation = transform.localRotation; // remember it
    }

    void LateUpdate() // runs every frame, after animations
    {
        // is this object on the chosen layer right now?
        bool isBent = gameObject.layer == LayerMask.NameToLayer(gpuLayerName);

        transform.localRotation = isBent
            ? originalRotation * Quaternion.Euler(gpuRotationOffset) // yes: rotate
            : originalRotation; // no (fixed): go back to original
    }
}