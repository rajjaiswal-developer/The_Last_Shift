using UnityEngine;

public class NotesJournalInput : MonoBehaviour
{
    public NotesJournalUI notesJournalUI; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (notesJournalUI.journalPanel.activeSelf)
            {
                notesJournalUI.CloseJournal();
            }
            else
            {
                notesJournalUI.OpenJournal();
            }
        }
    }
}
