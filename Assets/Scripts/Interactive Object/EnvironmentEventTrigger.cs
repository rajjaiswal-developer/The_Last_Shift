using UnityEngine;
using UnityEngine.Events;

public class EnvironmentEventTrigger : MonoBehaviour
{
    [Header("Event Activation Settings")]
    public bool triggerOnce = true;
    public bool requirePower = false;
    public FuseBoxPower fuseSystem;
    
    [Header("Activation Type")]
    public bool onPlayerEnter = true;
    public bool onInteract = false;

    [Header("Events To Activate")]
    public UnityEvent onEventTriggered;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!onPlayerEnter || hasTriggered) return;
        if (!IsPowerConditionMet()) return;

        if (other.CompareTag("Player"))
            TriggerEvent();
    }

    public void Interact()
    {
        if (!onInteract || hasTriggered) return;
        if (!IsPowerConditionMet()) return;
        TriggerEvent();
    }

    private bool IsPowerConditionMet()
    {
        if (requirePower && fuseSystem != null && !fuseSystem.powerOn)
            return false;
        return true;
    }

    private void TriggerEvent()
    {
        if (FindObjectOfType<TaskManager>() != null)
        {
            FindObjectOfType<TaskManager>().CompleteCurrentTask();
        }

        onEventTriggered?.Invoke();
        if (triggerOnce)
        {
            hasTriggered = true;
            gameObject.SetActive(false);
        }
    }

    public void ResetTriggeredState()
    {
        hasTriggered = false;
    }
}
