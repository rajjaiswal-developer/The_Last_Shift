using UnityEngine;
using TMPro;  // Make sure TextMeshPro namespace is included if you use TextMeshPro

public class PlayerInteractor : MonoBehaviour
{
    public float interactDistance = 3.5f;
    public LayerMask interactableLayer;
    public KeyCode interactKey = KeyCode.E;

    public GameObject interactPromptUI;  // Assign your UI Text GameObject here
    public Camera playerCamera;

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        // Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Check if ray hits interactable object
        if (Physics.Raycast(ray, out hit, interactDistance, interactableLayer))
        {
            if (interactPromptUI != null)
                interactPromptUI.SetActive(true);

            if (Input.GetKeyDown(interactKey))
            {
                Debug.Log("Interact key pressed");
                var interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    Debug.Log("Interactable found: " + interactable);
                    interactable.Interact();
                    var taskHandler = TaskDirectHandlers.Instance;
                    if (taskHandler != null)
                    {
                        taskHandler.RegisterInteraction(hit.collider.gameObject);
                    }
                    else
                    {
                        Debug.LogWarning("TaskDirectHandler instance not found.");
                    }
                }
            }
        }
        else
        {
            // Hide the prompt UI if nothing hit
            if (interactPromptUI != null)
                interactPromptUI.SetActive(false);
            Debug.Log("Raycast did not hit anything");
        }
    }
}
