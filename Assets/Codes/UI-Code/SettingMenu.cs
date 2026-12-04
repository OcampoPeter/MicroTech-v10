using UnityEngine; // The main Unity features
using UnityEngine.UI; // Lets us use Button

public class SettingsMenu : MonoBehaviour // The class name must match the file name: SettingsMenu
{ // Start of the class
    public GameObject mainButtons; // The object holding PLAY, Settings and QUIT
    public GameObject settingsPanel; // The panel holding the demo settings
    public Button settingsButton; // The Settings button on the main menu
    public Button backButton; // The Back button inside the settings panel

    void Start() // Unity runs this once when the scene starts
    { // Start of Start
        settingsButton.onClick.AddListener(OpenSettings); // Run OpenSettings when Settings is clicked
        backButton.onClick.AddListener(CloseSettings); // Run CloseSettings when Back is clicked
        CloseSettings(); // Start with the main menu showing and settings hidden
    } // End of Start

    public void OpenSettings() // Opens the settings screen
    { // Start of OpenSettings
        mainButtons.SetActive(false); // Hide PLAY, Settings and QUIT
        settingsPanel.SetActive(true); // Show the settings panel
    } // End of OpenSettings

    public void CloseSettings() // Goes back to the main menu
    { // Start of CloseSettings
        settingsPanel.SetActive(false); // Hide the settings panel
        mainButtons.SetActive(true); // Show PLAY, Settings and QUIT
    } // End of CloseSettings
} // End of the class