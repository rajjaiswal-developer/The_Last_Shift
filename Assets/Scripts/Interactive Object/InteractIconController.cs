using UnityEngine;

public class InteractIconController : MonoBehaviour
{
    public Transform playerCamera;            // Assign your PlayerCamera transform here
    public GameObject interactIconCanvas;    // Assigned the world space canvas here
    public float showDistance = 3f;

    void Start()
    {
        if (interactIconCanvas != null)
            interactIconCanvas.SetActive(false); // Hide at start
    }

    void Update()
    {
        if (playerCamera == null) return;

        float distance = Vector3.Distance(playerCamera.position, transform.position);

        if (distance <= showDistance)
        {
            if (!interactIconCanvas.activeSelf)
                interactIconCanvas.SetActive(true);

            // Make the icon face the player camera
            interactIconCanvas.transform.LookAt(playerCamera);
            interactIconCanvas.transform.rotation = Quaternion.LookRotation(interactIconCanvas.transform.position - playerCamera.position);
        }
        else
        {
            if (interactIconCanvas.activeSelf)
                interactIconCanvas.SetActive(false);
        }
    }
}
