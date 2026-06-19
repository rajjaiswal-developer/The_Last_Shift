using UnityEngine;

public class KeyPickup : MonoBehaviour, IInteractable
{
    public SingleDoorInteract singleDoorToUnlock;
    public DoubleDoorInteract leftDoorToUnlock;  // (NEW)
    public DoubleDoorInteract rightDoorToUnlock;  // (NEW)
    public string pickupMessage = "You picked up a key.";

    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    public void Interact()
    {
        bool unlocked = false;

        if (singleDoorToUnlock != null)
        {
            singleDoorToUnlock.UnlockDoor();
            unlocked = true;
            Debug.Log("Single Door Unlocked!");
        }

        if (leftDoorToUnlock != null)
        {
            leftDoorToUnlock.UnlockDoor();  // (NEW)
            unlocked = true;
            Debug.Log("Double Door Unlocked!");
        }

        if (rightDoorToUnlock != null)
        {
            rightDoorToUnlock.UnlockDoor();  // (NEW)
            unlocked = true;
            Debug.Log("Double Door Unlocked!");
        }

        if (unlocked)
        {
            PopupManager.Instance.ShowMessage(pickupMessage);
            // if (taskHandler != null)
            // {
            //     taskHandler.RegisterInteraction(taskIndex);
            // }
            TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);

            Destroy(gameObject); // remove the key only if something was unlocked
        }
    }
}
