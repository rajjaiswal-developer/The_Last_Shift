using System.Collections.Generic;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
    public static NoteManager Instance;

    private List<NoteDataSO> collectedNotes = new List<NoteDataSO>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddNote(NoteDataSO note)
    {
        if (!collectedNotes.Contains(note))
            collectedNotes.Add(note);
    }

    public List<NoteDataSO> GetNotes()
    {
        return new List<NoteDataSO>(collectedNotes);
    }
}
