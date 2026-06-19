using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TaskManager : MonoBehaviour
{
    public GameObject notebookPanel;         
    public TextMeshProUGUI notebookTextUI;  
    public static TaskManager Instance { get; private set; }

    private Queue<string> tasks = new Queue<string>();
    private List<string> completedTasks = new List<string>();   // Keeps history
    private string currentTask = "";

    void Start()
    {
        AddTask("Explore the reception and find the flashlight.");
        AddTask("Find the reception drawer keys to find all notes.");
        AddTask("Find the basement key & restore electricity.");
        AddTask("Unlock the maintenance room.");
        AddTask("Find the letter & keys in the maintenance room.");
        AddTask("Restore the fuse again & Find the letter");
        AddTask("Explore hallway and find Aanya's letter.");
        AddTask("Find the main Riya apartment key.");
        AddTask("Find the apartment letter & chest.");
        AddTask("Find the chest key and read 'Riya's Truth'.");
        DisplayNextTask();
        CloseNotebook();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (notebookPanel != null)
            {
                if (notebookPanel.activeSelf)
                    CloseNotebook();
                else
                    OpenNotebook();
            }
        }
    }

    public void AddTask(string taskDescription)
    {
        tasks.Enqueue(taskDescription);
    }

    public void DisplayNextTask()
    {
        if (!string.IsNullOrEmpty(currentTask))
            completedTasks.Add(currentTask);

        if (tasks.Count == 0)
        {
            currentTask = "All tasks completed.";
            ShowPopupMessage(currentTask);
            
            float totalPlayTime = 0f;
            var pauseController = FindObjectOfType<GameplayPauseController>();
            if (pauseController != null)
                totalPlayTime = pauseController.GetElapsedTime(); 

            var endingController = FindObjectOfType<EndingPanelController>();
            if (endingController != null)
            {
                endingController.ShowEnding(totalPlayTime);
            }

            return;
        }

        currentTask = tasks.Dequeue();
        ShowPopupMessage(currentTask);
    }

    private void ShowPopupMessage(string task)
    {
        string message = "Objective: " + task;
        if (PopupManager.Instance != null)
            PopupManager.Instance.ShowMessage(message);
        else
            Debug.LogWarning("PopupManager instance not found!");
    }

    public void CompleteCurrentTask()
    {
        DisplayNextTask();
    }

    // --- Notebook Methods Below ---

    public void OpenNotebook()
    {
        if (notebookPanel != null)
            notebookPanel.SetActive(true);

        if (notebookTextUI != null)
        {
            string logText = "";
            foreach (string completed in completedTasks)
                logText += "Done: " + completed + "\n";
            logText += "Current: " + currentTask;
            notebookTextUI.text = logText;
        }
    }

    public void CloseNotebook()
    {
        if (notebookPanel != null)
            notebookPanel.SetActive(false);
    }

    // // RefreshUI method as requested: refresh popup and notebook UI
    // public void RefreshUI()
    // {
    //     ShowPopupMessage(currentTask);

    //     if (notebookPanel != null && notebookPanel.activeSelf)
    //         OpenNotebook();
    // }
}
