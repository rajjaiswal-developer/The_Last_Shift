using UnityEngine;
using TMPro;

public class KeyHintNote : MonoBehaviour, IInteractable
{
    public TextMeshProUGUI popupText;
    public string[] hintLines;

    public void Interact()
    {
        string combinedHint = string.Join("\n", hintLines);
        popupText.text = combinedHint;
        // Show your popup message or UI here
        PopupManager.Instance.ShowMessage(combinedHint);
    }
}
