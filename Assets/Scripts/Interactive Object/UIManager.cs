public static class UIManager
{
    public static bool IsNoteUIOpen = false;
    public static bool IsDialogueUIOpen = false;
    public static bool IsKeypadUIOpen = false;

    public static bool IsAnyUIOpen()
    {
        return IsNoteUIOpen || IsDialogueUIOpen || IsKeypadUIOpen;
    }
}
