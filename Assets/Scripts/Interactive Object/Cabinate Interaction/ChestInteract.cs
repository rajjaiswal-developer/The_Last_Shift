using UnityEngine;
using System.Collections;

public class ChestInteract : MonoBehaviour, IInteractable
{
    [Header("Lock System")]
    public bool isLocked = false;
    public string lockedMessage = "This chest is locked.";
    public ChestKeyPickup requiredKey;  // Reference to the key script

    [Header("Animation Settings")]
    public float openAngle = 70f;           // How much to open (rotation angle)
    public float openSpeed = 2f;            // Animation speed
    public bool rotateAroundLocalZ = true;  // Always rotate around Z-axis for lid

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    [Header("Chest Key Spawn Settings")]
    public GameObject chestKeyPrefab;             // Prefab of the chest key to spawn
    public Transform[] chestKeySpawnPoints;       // Array of multiple spawn points for key
    private bool hasSpawnedKey = false;           // To ensure key spawns only once per chest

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

        closedRotation = transform.localRotation;

        // Rotate around Z-axis (like chest lid)
        if (rotateAroundLocalZ)
            openRotation = Quaternion.AngleAxis(openAngle, Vector3.forward) * closedRotation;
        else
            openRotation = Quaternion.AngleAxis(openAngle, Vector3.right) * closedRotation;
    }

    public void Interact()
    {
        if (isAnimating) return;

        // Handle locked logic
        if (isLocked)
        {
            if (requiredKey != null && !requiredKey.isCollected)
            {
                PlaySound(soundLocked);
                PopupManager.Instance.ShowMessage(lockedMessage);
                // if (taskHandler != null)
                // {
                //     taskHandler.RegisterInteraction(taskIndex);
                // }
                TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
                return;
            }
            else
            {
                UnlockChest();
                if (!hasSpawnedKey && chestKeyPrefab != null && chestKeySpawnPoints.Length > 0)
                {
                    SpawnChestKey();
                    hasSpawnedKey = true;
                }
            }
        }

        if (!hasSpawnedKey && chestKeyPrefab != null && chestKeySpawnPoints.Length > 0 && !isLocked)
        {
            SpawnChestKey();
            hasSpawnedKey = true;
        }

        if (isOpen)
            StartCoroutine(AnimateClose());
        else
            StartCoroutine(AnimateOpen());
    }
    
    // New method to spawn the chest key randomly at one of the spawn points
    private void SpawnChestKey()
    {
        int randIndex = Random.Range(0, chestKeySpawnPoints.Length);
        Transform spawnPoint = chestKeySpawnPoints[randIndex];
        Instantiate(chestKeyPrefab, spawnPoint.position, spawnPoint.rotation);
        Debug.Log("Chest key spawned at: " + spawnPoint.name);
    }

    private IEnumerator AnimateOpen()
    {
        isAnimating = true;
        PlaySound(soundOpen);

        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.localRotation = Quaternion.Slerp(closedRotation, openRotation, t);
            yield return null;
        }

        transform.localRotation = openRotation;
        isOpen = true;
        isAnimating = false;
    }

    private IEnumerator AnimateClose()
    {
        isAnimating = true;
        PlaySound(soundClose);

        float elapsed = 0f;
        float duration = 1f / openSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.localRotation = Quaternion.Slerp(openRotation, closedRotation, t);
            yield return null;
        }

        transform.localRotation = closedRotation;
        isOpen = false;
        isAnimating = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void UnlockChest()
    {
        isLocked = false;
        Debug.Log("Chest unlocked!");
    }
}
