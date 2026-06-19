using UnityEngine;
using System.Collections;

public class TaskDirectHandler : MonoBehaviour
{
    [System.Serializable]
    public class TaskObjects
    {
        public string taskName;
        public int numObjects;           // Number of objects required to complete this task
        public float completionDelay;    // Time in seconds to wait before completing task after all objects interacted
    }

    public TaskObjects[] tasks;
    private int[] interactionCounts;
    private bool[] isTaskCompleting;   // Flags to track if timer coroutine is running
    private int currentTask = 0;

    public GameObject maintenanceRoomTriggerObject;
    private const int MAINTENANCE_ROOM_TASK_INDEX = 4;

    void Start()
    {
        interactionCounts = new int[tasks.Length];
        isTaskCompleting = new bool[tasks.Length];
    }

    public void RegisterInteraction(int taskIndex)
    {
        if (taskIndex < 0 || taskIndex >= tasks.Length)
        {
            Debug.LogWarning("TaskDirectHandler: Invalid task index");
            return;
        }
        if (isTaskCompleting[taskIndex])
        {
            // Timer already running, just ignore
            return;
        }

        interactionCounts[taskIndex]++;
        if (interactionCounts[taskIndex] >= tasks[taskIndex].numObjects)
        {
            Debug.Log($"Task {taskIndex} '{tasks[taskIndex].taskName}' all objects found.");

            if (taskIndex == MAINTENANCE_ROOM_TASK_INDEX) // Set the index for maintenance room task
            {
                // For maintenance room task, activate trigger instead of completing immediately
                if (maintenanceRoomTriggerObject != null)
                    maintenanceRoomTriggerObject.SetActive(true);
            }
            else
            {
                // For other tasks, start timer and complete normally
                StartCoroutine(CompleteTaskAfterDelay(taskIndex, tasks[taskIndex].completionDelay));
                isTaskCompleting[taskIndex] = true;
            }
        }
    }

    private IEnumerator CompleteTaskAfterDelay(int taskIndex, float delay)
    {
        Debug.Log($"Task {taskIndex} '{tasks[taskIndex].taskName}' all objects found. Completing in {delay} seconds...");
        yield return new WaitForSeconds(delay);

        Debug.Log($"Task {taskIndex} '{tasks[taskIndex].taskName}' completed!");
        TaskManager.Instance.CompleteCurrentTask();

        currentTask++;
        isTaskCompleting[taskIndex] = false;
    }
}
