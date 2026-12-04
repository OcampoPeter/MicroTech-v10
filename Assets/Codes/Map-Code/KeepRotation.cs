using UnityEngine; // gives access to Unity features

// Keeps this object at the rotation it had before Play.
public class KeepRotation : MonoBehaviour // a component you add to an object
{
    Quaternion startRotation; // stores the original rotation

    void Awake() // runs once when the object loads
    {
        startRotation = transform.localRotation; // save the current rotation
    }

    void LateUpdate() // runs every frame, after Update and animations
    {
        transform.localRotation = startRotation; // put the saved rotation back
    }
}