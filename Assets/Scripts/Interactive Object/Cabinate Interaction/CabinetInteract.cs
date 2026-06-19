using UnityEngine;

public class CabinetInteract : MonoBehaviour, IInteractable
{
    [Header("Lock System")]
    public bool isLocked = false;
    public string lockedMessage = "This cabinet is locked.";
    public CabinateKeyPickup requiredKey;  

    [Header("Animation Settings")]
    public bool isSlidingDrawer = false;
    public float slideDistance = 0.5f;
    public Vector3 slideDirection = Vector3.right;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;
    private bool isAnimating = false;

    private AudioSource audioSource;
    public AudioClip soundOpen;
    public AudioClip soundClose;
    public AudioClip soundLocked;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        closedPosition = transform.localPosition;
        openPosition = closedPosition + slideDirection.normalized * slideDistance;

        closedRotation = transform.localRotation;
        openRotation = Quaternion.Euler(0, openAngle, 0) * closedRotation;
    }

    public void Interact()
    {
        if (isAnimating) return;

        if (isLocked)
        {
            if (requiredKey != null && !requiredKey.isCollected)
            {
                PlaySound(soundLocked);
                PopupManager.Instance.ShowMessage(lockedMessage);
                return;
            }
            else
            {
                UnlockCabinet();
            }
        }

        if (isOpen)
            StartCoroutine(AnimateClose());
        else
            StartCoroutine(AnimateOpen());
    }

    private System.Collections.IEnumerator AnimateOpen()
    {
        isAnimating = true;
        PlaySound(soundOpen);

        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (isSlidingDrawer)
                transform.localPosition = Vector3.Lerp(closedPosition, openPosition, t);
            else
                transform.localRotation = Quaternion.Slerp(closedRotation, openRotation, t);

            yield return null;
        }

        if (isSlidingDrawer)
            transform.localPosition = openPosition;
        else
            transform.localRotation = openRotation;

        isOpen = true;
        isAnimating = false;
    }

    private System.Collections.IEnumerator AnimateClose()
    {
        isAnimating = true;
        PlaySound(soundClose);

        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (isSlidingDrawer)
                transform.localPosition = Vector3.Lerp(openPosition, closedPosition, t);
            else
                transform.localRotation = Quaternion.Slerp(openRotation, closedRotation, t);

            yield return null;
        }

        if (isSlidingDrawer)
            transform.localPosition = closedPosition;
        else
            transform.localRotation = closedRotation;

        isOpen = false;
        isAnimating = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void UnlockCabinet()
    {
        isLocked = false;
        Debug.Log("Cabinet unlocked.");
    }
}
