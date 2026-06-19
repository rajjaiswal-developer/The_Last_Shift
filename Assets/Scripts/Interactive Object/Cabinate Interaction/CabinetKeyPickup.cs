using UnityEngine;

public class CabinateKeyPickup : MonoBehaviour, IInteractable
{
    public bool isCollected = false;
    public string pickupMessage = "You picked up a key.";
    public CabinetInteract cabinetToUnlock;

    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    public void Interact()
    {
        isCollected = true;

        if (cabinetToUnlock != null)
            cabinetToUnlock.UnlockCabinet();

        PopupManager.Instance.ShowMessage(pickupMessage);
        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }
        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
        Destroy(gameObject, 0.1f);
    }
}
