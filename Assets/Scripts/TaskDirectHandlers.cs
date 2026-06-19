using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TaskDirectHandlers : MonoBehaviour
{
    [System.Serializable]
    public class TaskObjects
    {
        public string taskName;
        public GameObject[] objectsToInteract;    
        public float completionDelay;           
    }

    public TaskObjects[] tasks;
    private List<bool[]> interactedFlags;

    private int currentTask = 0;

    public static TaskDirectHandlers Instance;

    public GameObject maintenanceRoomTriggerObject;
    private const int MAINTENANCE_ROOM_TASK_INDEX = 4;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Start()
    {
        interactedFlags = new List<bool[]>();

        for (int t = 0; t < tasks.Length; t++)
        {
            var flags = new bool[tasks[t].objectsToInteract.Length];
            interactedFlags.Add(flags);
        }
    }

    // Call this when a player interacts with an object in the scene
    // This function detects which task and object this belongs to and marks interacted internally
    public void RegisterInteraction(GameObject interactedObject)
    {
        for (int t = 0; t < tasks.Length; t++)
        {
            var task = tasks[t];
            for (int i = 0; i < task.objectsToInteract.Length; i++)
            {
                if (task.objectsToInteract[i] == interactedObject)
                {
                    if (interactedFlags[t][i]) 
                        return; 

                    interactedFlags[t][i] = true;
                    Debug.Log($"Interaction registered on task {t} object {i}");

                    if (t == currentTask)
                    {
                        if (AllObjectsInteracted(t))
                        {
                            OnTaskCompleted(t);
                        }
                    }
                    return;
                }
            }
        }
    }

    private bool AllObjectsInteracted(int taskIndex)
    {
        foreach (bool flag in interactedFlags[taskIndex])
        {
            if (!flag)
                return false;
        }
        return true;
    }

    private void OnTaskCompleted(int taskIndex)
    {
        Debug.Log($"Task {taskIndex} '{tasks[taskIndex].taskName}' completed");

        if (taskIndex == MAINTENANCE_ROOM_TASK_INDEX)
        {
            if (maintenanceRoomTriggerObject != null)
                maintenanceRoomTriggerObject.SetActive(true);
        }
        else
        {
            StartCoroutine(CompleteTaskAfterDelay(taskIndex, tasks[taskIndex].completionDelay));
        }
    }

    private IEnumerator CompleteTaskAfterDelay(int taskIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        TaskManager.Instance.CompleteCurrentTask();
        currentTask++;
        
        // After moving to next task, check if any already interacted objects mark it complete instantly
        if (currentTask < tasks.Length && AllObjectsInteracted(currentTask))
        {
            OnTaskCompleted(currentTask);
        }
    }
}
