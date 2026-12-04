using TMPro; // Lets us change TextMeshPro text
using UnityEngine; // The main Unity features
using UnityEngine.UI; // Lets us use Button

public class DemoSettings : MonoBehaviour // The class name must match the file name: DemoSettings
{ // Start of the class
    public Button volumeButton; // The Volume button
    public Button fullscreenButton; // The Fullscreen button
    public TMP_Text volumeText; // The text shown on the Volume button
    public TMP_Text fullscreenText; // The text shown on the Fullscreen button

    private int volume = 100; // The pretend volume, starting at 100
    private bool fullscreen = true; // The pretend fullscreen choice, starting as ON

    void Start() // Unity runs this once when the scene starts
    { // Start of Start
        volumeButton.onClick.AddListener(ChangeVolume); // Run ChangeVolume when Volume is clicked
        fullscreenButton.onClick.AddListener(ChangeFullscreen); // Run ChangeFullscreen when Fullscreen is clicked
        UpdateText(); // Show the starting values on the buttons
    } // End of Start

    void ChangeVolume() // Changes only the volume number on screen
    { // Start of ChangeVolume
        volume = volume - 25; // Lower the number by 25
        if (volume < 0) volume = 100; // After 0, go back to 100
        UpdateText(); // Refresh the button text
    } // End of ChangeVolume

    void ChangeFullscreen() // Changes only the ON or OFF word on screen
    { // Start of ChangeFullscreen
        fullscreen = !fullscreen; // Flip ON to OFF, or OFF to ON
        UpdateText(); // Refresh the button text
    } // End of ChangeFullscreen

    void UpdateText() // Writes the current values onto the buttons
    { // Start of UpdateText
        volumeText.text = "Volume: " + volume + "%"; // Example: Volume: 75%
        fullscreenText.text = "Fullscreen: " + (fullscreen ? "ON" : "OFF"); // Example: Fullscreen: OFF
    } // End of UpdateText
} // End of the class