using UnityEngine;
using TMPro; // Assuming TextMeshPro for UI

public class DoubleDoorInteract : MonoBehaviour, IInteractable
{
    public bool isLocked = false;
    public string lockedMessage = "The door is locked.";

    // References to the two door gate transforms
    public Transform leftGate;
    public Transform rightGate;

    // Rotation angles for opening (relative to start rotation)
    public float leftOpenAngle = 90f;
    public float rightOpenAngle = -90f;

    private bool isOpen = false;

    public AudioClip lockDoorSound;
    public AudioClip doorOpenSound;     // Door Sound
    public AudioClip doorCloseSound;

    private AudioSource audioSource;

    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;
    private Quaternion leftOpenRot;
    private Quaternion rightOpenRot;

    public GameObject lockIconUI;       // UI GameObject for Lock Icon + message
    public TextMeshProUGUI lockMessageText;  // Text to show message alongside icon
    public float lockMessageDisplayTime = 2f;

    void Start()
    {
        if (leftGate == null || rightGate == null)
        {
            Debug.LogError("Please assign leftGate and rightGate transforms in inspector.");
            enabled = false;
            return;
        }
        leftClosedRot = leftGate.localRotation;
        rightClosedRot = rightGate.localRotation;

        audioSource = gameObject.AddComponent<AudioSource>();

        leftOpenRot = Quaternion.Euler(0, leftOpenAngle, 0) * leftClosedRot;
        rightOpenRot = Quaternion.Euler(0, rightOpenAngle, 0) * rightClosedRot;
    }

    public void Interact()
    {
        if (isLocked)
        {
            Debug.Log(lockedMessage);  // Change with your UI message if needed
            ShowLockMessage();
            PlaySound(lockDoorSound);
            return;
        }

        if (isOpen)
        {
            StopAllCoroutines();
            StartCoroutine(RotateDoor(leftGate, leftClosedRot));
            StartCoroutine(RotateDoor(rightGate, rightClosedRot));
            PlaySound(doorOpenSound);
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(RotateDoor(leftGate, leftOpenRot));
            StartCoroutine(RotateDoor(rightGate, rightOpenRot));
            PlaySound(doorCloseSound);
        }

        isOpen = !isOpen;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    System.Collections.IEnumerator RotateDoor(Transform doorPart, Quaternion targetRot)
    {
        float t = 0f;
        Quaternion startRot = doorPart.localRotation;
        while (t < 1f)
        {
            t += Time.deltaTime * 2f;
            doorPart.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        doorPart.localRotation = targetRot;
    }

    // METHOD to unlock door externally (e.g., by key)
    public void UnlockDoor()
    {
        isLocked = false;
    }

    // METHODS for showing lock popup
    void ShowLockMessage()
    {
        if (lockIconUI != null && lockMessageText != null)
        {
            lockMessageText.text = lockedMessage;
            lockIconUI.SetActive(true);
            CancelInvoke(nameof(HideLockMessage));
            Invoke(nameof(HideLockMessage), lockMessageDisplayTime);
        }
    }

    void HideLockMessage()
    {
        if (lockIconUI != null)
            lockIconUI.SetActive(false);
    }
}
