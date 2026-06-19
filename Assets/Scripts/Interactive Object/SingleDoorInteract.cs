using UnityEngine;
using TMPro; // Assuming TextMeshPro for UI

public class SingleDoorInteract : MonoBehaviour, IInteractable
{
    public bool isLocked = true;
    public string lockedMessage = "The Door is Locked.";

    public Transform doorGate;
    public float openAngle = 90f;

    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    public AudioClip lockDoorSound;     // Sound when door is locked
    public AudioClip doorOpenSound;     // Sound when door opens with key
    public AudioClip doorCloseSound;

    private AudioSource audioSource;

    public GameObject lockIconUI;       // UI GameObject for Lock Icon + message
    public TextMeshProUGUI lockMessageText;  // Text to show message alongside icon
    public float lockMessageDisplayTime = 2f;

    void Start()
    {
        if (doorGate == null)
        {
            Debug.LogError("Assign doorGate transform.");
            enabled = false;
            return;
        }

        closedRot = doorGate.localRotation;
        openRot = Quaternion.Euler(0, openAngle, 0) * closedRot;

        audioSource = gameObject.AddComponent<AudioSource>();

        if(lockIconUI != null)
            lockIconUI.SetActive(false); // Hide lock UI initially
    }

    public void Interact()
    {
        if (isLocked)
        {
            PlaySound(lockDoorSound);
            ShowLockMessage();
            return;
        }

        StopAllCoroutines();

        if (!isOpen)
        {
            StartCoroutine(RotateDoor(doorGate, openRot));
            PlaySound(doorOpenSound);
            isOpen = true;
        }
        else
        {
            StartCoroutine(RotateDoor(doorGate, closedRot));
            PlaySound(doorCloseSound);
            isOpen = false;
        }
    }

    private System.Collections.IEnumerator RotateDoor(Transform doorPart, Quaternion targetRot)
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

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    public void UnlockDoor()
    {
        isLocked = false;
    }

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
