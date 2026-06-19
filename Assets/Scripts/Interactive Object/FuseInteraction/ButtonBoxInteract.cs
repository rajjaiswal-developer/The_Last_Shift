using UnityEngine;

public class ButtonBoxInteract : MonoBehaviour, IInteractable
{
    public FuseBoxPower fuseBoxPower;
    public string activatedMessage = "Light Turned ON!";

    [Header("Audio")]
    public AudioClip buttonSound;
    private AudioSource audioSource;

    private bool hasActivated = false;

    public GameObject HorrorEventTriggerObject;

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void Interact()
    {
        if (hasActivated) return; // Prevent multiple presses

        Debug.Log("ButtonBoxInteract Interact called.");

        if (fuseBoxPower == null)
        {
            Debug.LogError("FuseBoxPower reference missing.");
            return;
        }

        fuseBoxPower.SetPower(true);
        hasActivated = true;

        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }
        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);

        if (audioSource != null && buttonSound != null)
            audioSource.PlayOneShot(buttonSound);

        if (PopupManager.Instance != null)
        {
            PopupManager.Instance.ShowMessage(activatedMessage);
            if (HorrorEventTriggerObject != null)
                HorrorEventTriggerObject.SetActive(true);
        }
    }

    public void ResetActivation()
    {
        hasActivated = false;
    }
}
