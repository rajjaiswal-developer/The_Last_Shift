using UnityEngine;
using System.Collections.Generic;

public class ZoneLightController : MonoBehaviour
{
    public List<Light> zoneLights = new List<Light>();
    [HideInInspector] public bool isActiveZone = false;

    public void SetLights(bool on)
    {
        foreach (Light l in zoneLights)
        {
            if (l != null)
                l.enabled = on;
        }
        isActiveZone = on;
    }
}
