using UnityEngine; // Gives access to the TextArea attribute

[System.Serializable] // Lets Unity show this class in the Inspector
public class DamageInfo
{
    public string damageName; // The damage name shown on the right panel (Fried, Bent, Missing parts)
    [TextArea] public string cause; // What causes this damage
    [TextArea] public string avoid; // How to avoid this damage

    public DamageInfo(string name) // Constructor that sets the damage name
    {
        damageName = name; // Save the name
    }
}