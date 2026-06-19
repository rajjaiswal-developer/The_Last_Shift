using System.Collections.Generic;
using UnityEngine;

public class FuseBoxPower : MonoBehaviour
{
    [Header("Fuse Indicator Lights")]
    public Light redLight;
    public Light greenLight;

    [Header("Direct Lights (Always On When Fuse Is ON)")]
    public List<Light> directLights = new List<Light>();

    [Header("Audio")]
    public AudioClip powerOnSound;
    public AudioClip powerOffSound;
    private AudioSource audioSource;

    public bool powerOn = false;

    [Header("Zone Light System")]
    public PlayerZoneTracker playerZoneTracker;  // Reference to player's zone tracker component

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        SetPower(false); // Start with fuse off
    }

    public void SetPower(bool on)
    {
        powerOn = on;

        if (redLight != null)
            redLight.enabled = !on;
        if (greenLight != null)
            greenLight.enabled = on;

        foreach (Light l in directLights)
        {
            if (l != null)
                l.enabled = on;
        }

        LightSwitch[] allSwitches = FindObjectsOfType<LightSwitch>();
        foreach (LightSwitch sw in allSwitches)
            sw.UpdateMainPowerState(on);

        if (audioSource != null)
        {
            audioSource.clip = on ? powerOnSound : powerOffSound;
            audioSource.Play();
        }

        if (on)
        {
            EnvironmentEventTrigger[] triggers = FindObjectsOfType<EnvironmentEventTrigger>();
            foreach (var trigger in triggers)
                trigger.ResetTriggeredState();
        } 
        else
        {
            PopupManager.Instance.ShowMessage("Main Power Lost! No Power.");

            ButtonBoxInteract[] buttons = FindObjectsOfType<ButtonBoxInteract>();
            foreach (var btn in buttons)
                btn.ResetActivation();
        }

        // Update lights based on player's current zone only if playerZoneTracker assigned
        if (playerZoneTracker != null)
        {
            playerZoneTracker.UpdateLights();
        }
    }

    public void TogglePower()
    {
        SetPower(!powerOn);
    }
}
