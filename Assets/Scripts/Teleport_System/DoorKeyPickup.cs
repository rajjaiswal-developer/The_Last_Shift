using UnityEngine;

public class DoorKeyPickup : MonoBehaviour, IInteractable
{
    public TeleportTrigger teleportTrigger;  // The teleport that this key unlocks
    public string pickupMessage = "You picked up the door key!";

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    public void Interact()
    {
        if (teleportTrigger != null)
        {
            teleportTrigger.SetPlayerHasKey(true);
        }
        PopupManager.Instance.ShowMessage(pickupMessage);

        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }

        Destroy(gameObject, 0.1f);
    }
}
