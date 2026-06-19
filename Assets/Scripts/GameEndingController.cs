using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class EndingPanelController : MonoBehaviour
{
    public GameObject endingPanel;
    public TextMeshProUGUI thankYouText;
    public TextMeshProUGUI playTimeText;
    public Button returnToMenuButton;

    private float totalPlayTime;

    void Start()
    {
        endingPanel.SetActive(false);
        returnToMenuButton.onClick.AddListener(OnReturnToMenuClicked);
    }

    public void ShowEnding(float playTime)
    {
        totalPlayTime = playTime;

        endingPanel.SetActive(true);

        if (thankYouText != null)
        {
            thankYouText.text = "Thank you for Playing — The Last Shift";
        }

        if (playTimeText != null)
        {
            var t = System.TimeSpan.FromSeconds(totalPlayTime);
            playTimeText.text = $"Your playtime: {t.Minutes:D2}:{t.Seconds:D2}";
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    private void OnReturnToMenuClicked()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenuScene");  // Adjust if different
    }
}