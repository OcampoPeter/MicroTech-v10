using System.Collections.Generic; // lets us use HashSet
using UnityEngine; // Unity basics

public static class TutorialProgress // remembers tutorial progress between scenes
{
    public static bool PcDelivered; // true once RAM, GPU and CPU are handled
    public static bool PartsDelivered; // true once every part is handled
    public static readonly HashSet<string> Sent = new HashSet<string>(); // ids of everything the chute has sent

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] // runs when Play is pressed
    static void ClearOnPlay() // resets the saved progress
    {
        PcDelivered = false; // main parts are not done
        PartsDelivered = false; // all parts are not done
        Sent.Clear(); // nothing was sent yet
    }
}