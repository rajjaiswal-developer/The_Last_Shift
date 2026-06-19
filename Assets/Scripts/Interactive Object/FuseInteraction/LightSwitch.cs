using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LightSwitch : MonoBehaviour, IInteractable
{
    [Header("Controlled Lights (Multiple Allowed)")]
    public List<Light> controlledLights = new List<Light>();

    private bool isOn = false;
    private bool hasPower = false;

    [Header("Audio")]
    public AudioClip switchSound;
    public AudioClip noPowerSound;
    private AudioSource audioSource;

    [Header("UI Feedback")]
    public string noPowerMessage = "No Power!";
    // public GameObject popupUI;
    // public TextMeshProUGUI popupText;
    // public float popupDuration = 2f;

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        TurnLights(false);
        // if (popupUI != null) popupUI.SetActive(false);
    }

    public void Interact()
    {
        if (!hasPower)
        {
            if (noPowerSound != null)
                audioSource.PlayOneShot(noPowerSound);

            // ShowPopup(noPowerMessage);
            PopupManager.Instance?.ShowMessage(noPowerMessage);
            return;
        }
        
        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }
        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);

        isOn = !isOn;
        TurnLights(isOn);

        if (switchSound != null)
            audioSource.PlayOneShot(switchSound);
    }

    private void TurnLights(bool state)
    {
        foreach (Light l in controlledLights)
        {
            if (l != null)
                l.enabled = state && hasPower;
        }
    }

    // Called by FuseBoxPower when main power changes
    public void UpdateMainPowerState(bool power)
    {
        hasPower = power;
        if (!power)
        {
            // Turn off all lights if power lost
            TurnLights(false);
        }
    }

    // private void ShowPopup(string message)
    // {
    //     if (popupUI != null && popupText != null)
    //     {
    //         popupText.text = message;
    //         popupUI.SetActive(true);
    //         CancelInvoke(nameof(HidePopup));
    //         Invoke(nameof(HidePopup), popupDuration);
    //     }
    // }

    // private void HidePopup()
    // {
    //     if (popupUI != null)
    //         popupUI.SetActive(false);
    // }
}
