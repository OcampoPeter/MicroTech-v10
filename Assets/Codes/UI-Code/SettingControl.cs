using UnityEngine; // The main Unity features
using UnityEngine.UI; // Lets us use Slider and Toggle
using TMPro; // Lets us use TextMeshPro text

public class SettingsControls : MonoBehaviour // The class name must match the file name: SettingsControls
{ // Start of the class
    public Slider volumeSlider; // The volume slider
    public Toggle fullscreenToggle; // The fullscreen checkbox
    public TMP_Text volumeText; // The text on the Volume button
    public TMP_Text fullscreenText; // The text on the Fullscreen button

    void Start() // Unity runs this once, the first time the panel is shown
    { // Start of Start
        volumeSlider.SetValueWithoutNotify(AudioListener.volume); // Move the slider to the current volume
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen); // Tick the box if the game is fullscreen
        ShowVolumeText(volumeSlider.value); // Show the starting volume
        ShowFullscreenText(fullscreenToggle.isOn); // Show the starting ON or OFF
        volumeSlider.onValueChanged.AddListener(ChangeVolume); // Run ChangeVolume when the slider moves
        fullscreenToggle.onValueChanged.AddListener(ChangeFullscreen); // Run ChangeFullscreen when the box is clicked
    } // End of Start

    void ChangeVolume(float value) // value goes from 0 to 1
    { // Start of ChangeVolume
        AudioListener.volume = value; // Set the volume of the whole game
        ShowVolumeText(value); // Update the volume text
    } // End of ChangeVolume

    void ChangeFullscreen(bool isOn) // isOn is true when the box is ticked
    { // Start of ChangeFullscreen
        Screen.fullScreen = isOn; // Turn fullscreen on or off
        ShowFullscreenText(isOn); // Update the fullscreen text
    } // End of ChangeFullscreen

    void ShowVolumeText(float value) // Writes the volume text
    { // Start of ShowVolumeText
        volumeText.text = "Volume: " + Mathf.RoundToInt(value * 100) + "%"; // Show the volume as a percentage
    } // End of ShowVolumeText

    void ShowFullscreenText(bool isOn) // Writes the fullscreen text
    { // Start of ShowFullscreenText
        fullscreenText.text = "Fullscreen: " + (isOn ? "ON" : "OFF"); // Show ON or OFF
    } // End of ShowFullscreenText
} // End of the class