using UnityEngine;
using System.Collections.Generic;

public class PlayerZoneTracker : MonoBehaviour
{
    public List<ZoneLightController> activeZones = new List<ZoneLightController>();
    public ZoneLightController[] allZones;
    public FuseBoxPower fuseBoxPower;

    void Start()
    {
        foreach (var zone in allZones)
            zone.SetLights(false);
    }

    void OnTriggerEnter(Collider other)
    {
        ZoneLightController zone = other.GetComponent<ZoneLightController>();
        if (zone != null && !activeZones.Contains(zone))
        {
            activeZones.Add(zone);
            UpdateLights();
        }
    }

    void OnTriggerExit(Collider other)
    {
        ZoneLightController zone = other.GetComponent<ZoneLightController>();
        if (zone != null && activeZones.Contains(zone))
        {
            activeZones.Remove(zone);
            UpdateLights();
        }
    }

    public void UpdateLights()
    {
        if (fuseBoxPower == null || !fuseBoxPower.powerOn)
        {
            foreach (var zone in allZones)
                zone.SetLights(false);
            return;
        }

        foreach (var zone in allZones)
            zone.SetLights(activeZones.Contains(zone)); // Only light if zone active (possibly multiple)
    }
}
