using UnityEngine;

public class FlashlightController : MonoBehaviour, IInteractable
{
    public string pickUpMessage = "I got a Flashlight";
    public Transform playerHand;          // Assign player hand transform in inspector
    public Transform playerCamera;        // Assign player camera transform here
    public Light flashlightLight;         // Assign child spot light here
    private AudioSource audioSource;
    public AudioClip switchSound;       // Assign switch sound effect
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex; // Assign in inspector (which task this belongs to)

    private bool isHeld = false;
    private bool isOn = false;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (flashlightLight != null)
            flashlightLight.enabled = false;   // Start flashlight off
    }

    void Update()
    {
        if (isHeld)
        {
            // Follow player hand position and camera rotation
            transform.position = playerHand.position;
            transform.rotation = playerCamera.rotation;

            if (Input.GetKeyDown(KeyCode.F))
            {
                ToggleFlashlight();
            }
        }
    }

    public void Interact()
    {
        Debug.Log("Flashlight Interact() called");  // Add this log for certainty
        if (!isHeld)
        {
            PickUpFlashlight();
            PopupManager.Instance.ShowMessage(pickUpMessage);
        }
        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }
    }

    private void PickUpFlashlight()
    {
        if (playerHand == null || playerCamera == null)
        {
            Debug.LogWarning("Player hand or camera reference not assigned.");
            return;
        }

        // Attach flashlight near hand
        transform.position = playerHand.position;
        transform.rotation = playerCamera.rotation;
        transform.parent = null; // Keep unparented for smooth rotation or parent if you want

        isHeld = true;

        ToggleFlashlight(false); // Start off

        // Disable colliders so no interference
        if (TryGetComponent(out Collider col))
            col.enabled = false;
        if (TryGetComponent(out Rigidbody rb))
            rb.isKinematic = true;
    }

    public void ToggleFlashlight(bool playSound = true)
    {
        isOn = !isOn;
        if (flashlightLight != null)
            flashlightLight.enabled = isOn;
        if (playSound && switchSound != null)
            PlaySound(switchSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
