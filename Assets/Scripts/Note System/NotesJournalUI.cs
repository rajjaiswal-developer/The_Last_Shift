using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class NotesJournalUI : MonoBehaviour
{
    public GameObject journalPanel;
    public RectTransform contentContainer;
    public GameObject noteButtonPrefab;
    public TextMeshProUGUI noteContentText;
    public Button closeButton;

    public MouseLook mouseLook;
    
    private List<GameObject> buttons = new List<GameObject>();

    void Start()
    {
        journalPanel.SetActive(false);
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => CloseJournal());
        }
    }

    public void OpenJournal()
    {
        journalPanel.SetActive(true);
        PopulateNotes();
        mouseLook.SetCursorLock(false);
    }

    public void CloseJournal()
    {
        journalPanel.SetActive(false);
        mouseLook.SetCursorLock(true);
    }

    void PopulateNotes()
    {
        foreach (var b in buttons)
            Destroy(b);
        buttons.Clear();

        var allNotes = NoteManager.Instance.GetNotes();

        foreach (var n in allNotes)
        {
            var btnObj = Instantiate(noteButtonPrefab, contentContainer);
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = n.title;
            btnObj.GetComponent<Button>().onClick.AddListener(() => ShowNote(n));
            buttons.Add(btnObj);
        }

        if (allNotes.Count > 0)
            ShowNote(allNotes[0]);
        else
            noteContentText.text = "No notes collected yet.";
    }

    void ShowNote(NoteDataSO note)
    {
        noteContentText.text = note.content;
    }
}
