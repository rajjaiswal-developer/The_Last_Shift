using UnityEngine;
using TMPro;
using System.Collections;

public class NotesPickup : MonoBehaviour, IInteractable
{
    public NoteDataSO noteAsset;
    public GameObject noteUIPanel;
    public TextMeshProUGUI noteUIText;
    public DialogueSystem dialogueSystem;
    public MouseLook mouseLook;

    public string[] dialoguesAfterNote;

    private bool isAnyNoteOpen = false;

    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex; // Assign in inspector (which task this belongs to)

    void Update()
    {
        // if (isNoteOpen && Input.GetKeyDown(KeyCode.Escape))
        // {
        //     StartCoroutine(CloseNoteAndStartDialogue());
        // }
    }

    public void Interact()
    {
        noteUIText.text = noteAsset.content;
        noteUIPanel.SetActive(true);
        if (isAnyNoteOpen) return;
        isAnyNoteOpen = true;

        UIManager.IsNoteUIOpen = true;

        if (mouseLook != null)
            mouseLook.SetCursorLock(false);

        Debug.Log($"Interacting with note: {gameObject.name}");

        var closeButton = noteUIPanel.GetComponentInChildren<UnityEngine.UI.Button>();
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();  
            closeButton.onClick.AddListener(OnCloseNoteButton);
        }
    }

    public void OnCloseNoteButton()
    {
        StartCoroutine(CloseNoteAndStartDialogue());
    }

    IEnumerator CloseNoteAndStartDialogue()
    {
        noteUIPanel.SetActive(false);
        isAnyNoteOpen = false;

        UIManager.IsNoteUIOpen = false;

        if (mouseLook != null)
            mouseLook.SetCursorLock(true);

        // Save note only after closing UI
        NoteManager.Instance.AddNote(noteAsset);
        Debug.Log($"Closing note: {gameObject.name}");

        yield return null;

        if (dialoguesAfterNote != null && dialoguesAfterNote.Length > 0)
        {
            if (dialoguesAfterNote.Length == 1)
            {
                dialogueSystem.StartSimpleDialogue(dialoguesAfterNote[0]);
            }
            else
            {
                dialogueSystem.StartDialogue(dialoguesAfterNote, new string[0], null);
            }
        }

        // if (taskHandler != null)
        // {
        //     taskHandler.RegisterInteraction(taskIndex);
        // }

        Destroy(gameObject);
    }
}
