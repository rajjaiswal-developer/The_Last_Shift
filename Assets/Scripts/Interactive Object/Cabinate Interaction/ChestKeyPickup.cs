using UnityEngine;

public class ChestKeyPickup : MonoBehaviour, IInteractable
{
    public bool isCollected = false;
    public string pickupMessage = "You picked up a chest key.";
    public ChestInteract chestToUnlock;  // Reference to the chest this key unlocks

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    public void Interact()
    {
        isCollected = true;

        if (chestToUnlock != null)
            chestToUnlock.UnlockChest();

        PopupManager.Instance.ShowMessage(pickupMessage);

        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }

        Debug.Log(pickupMessage);
        Destroy(gameObject, 0.1f);
    }
}
