using UnityEngine;

[CreateAssetMenu(fileName = "NewNote", menuName = "Notes/Note Data", order = 1)]
public class NoteDataSO : ScriptableObject
{
    public string title;
    [TextArea(3, 10)]  
    public string content;
    public Sprite icon;  
}
