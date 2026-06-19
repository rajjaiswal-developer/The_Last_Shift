using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UsernameManager : MonoBehaviour
{
    public GameObject usernamePanel;   
    public TMP_InputField usernameInputField;
    public TextMeshProUGUI welcomeText;  
    private const string PlayerPrefUsernameKey = "PLAYER_USERNAME";

    void Start()
    {
        if (PlayerPrefs.HasKey(PlayerPrefUsernameKey))
        {
            string username = PlayerPrefs.GetString(PlayerPrefUsernameKey);
            ShowWelcome(username);
            usernamePanel.SetActive(false);
        }
        else
        {
            usernamePanel.SetActive(true);
        }
    }

    public void OnUsernameEntered()
    {
        string username = usernameInputField.text.Trim();
        if (!string.IsNullOrEmpty(username))
        {
            PlayerPrefs.SetString(PlayerPrefUsernameKey, username);
            PlayerPrefs.Save();

            ShowWelcome(username);
            usernamePanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Username cannot be empty.");
        }
    }

    private void ShowWelcome(string username)
    {
        if (welcomeText != null)
            welcomeText.text = $"Welcome, Ready To Play {username}";
    }
}
