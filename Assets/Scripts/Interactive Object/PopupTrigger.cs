using UnityEngine;

public class PopupTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    public bool triggerOnce = true;
    public bool requirePower = false;
    public FuseBoxPower fuseSystem;

    [Header("Activation")]
    public bool onPlayerEnter = true;  // Trigger on player collision enter
    public bool onInteract = false;    // Trigger on interact call

    [Header("Popup Message")]
    [TextArea(2,5)]
    public string popupMessage = "Default Popup Message";

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!onPlayerEnter || hasTriggered)
            return;

        if (!IsPowerConditionMet())
            return;

        if (other.CompareTag("Player"))
        {
            TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);
            TriggerPopup();
        }
    }

    public void Interact()
    {
        if (!onInteract || hasTriggered)
            return;

        if (!IsPowerConditionMet())
            return;

        TriggerPopup();
    }

    private bool IsPowerConditionMet()
    {
        if (requirePower && fuseSystem != null && !fuseSystem.powerOn)
            return false;
        return true;
    }

    private void TriggerPopup()
    {
        PopupManager.Instance.ShowMessage(popupMessage);

        if (triggerOnce)
        {
            hasTriggered = true;
            gameObject.SetActive(false);
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
        gameObject.SetActive(true);
    }
}
