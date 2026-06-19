using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 
using TMPro;

public class GameplayPauseController : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject controlsPanel;
    public GameObject optionsPanel;

    public Slider soundVolumeSlider;
    public Slider mouseSensitivitySlider;

    public TextMeshProUGUI playTimeText; 

    private bool gamePaused = false;
    private bool wasPausedFromPauseMenu = true;

    private float elapsedTime = 0f;       
    private const string PlayerPrefPlayTimesKey = "PLAY_TIMES"; 
    private const string PlayerPrefGameCountKey = "GAME_COUNT"; 
    public CanvasGroup keypadCanvasGroup;

    void Start()
    {
        elapsedTime = 0f;
        UpdatePlayTimeUI();

        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(false);

        gamePaused = false;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!gamePaused)
        {
            elapsedTime += Time.unscaledDeltaTime; 
            UpdatePlayTimeUI();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel.activeSelf)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(false);
        Time.timeScale = 0f; // Pause game time
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (keypadCanvasGroup != null)
        {
            keypadCanvasGroup.interactable = false;
            keypadCanvasGroup.blocksRaycasts = false;
        }

        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        MouseLook mouseLook = FindObjectOfType<MouseLook>();
        if (playerMovement != null) playerMovement.enabled = false;
        if (mouseLook != null) mouseLook.enabled = false;

        EventSystem.current.sendNavigationEvents = true;
        gamePaused = true;

        UpdatePlayTimeUI();
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(false);
        Time.timeScale = 1f; // Resume game time
        if (UIManager.IsAnyUIOpen())
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
        MouseLook mouseLook = FindObjectOfType<MouseLook>();
        if (playerMovement != null) playerMovement.enabled = true;
        if (mouseLook != null) mouseLook.enabled = true;

        gamePaused = false;
    }

    public void OnControlsClicked()
    {
        wasPausedFromPauseMenu = true;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void OnOptionsClicked()
    {
        wasPausedFromPauseMenu = true;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void OnBackFromControls()
    {
        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OnBackFromOptions()
    {
        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OnExitToMainMenuClicked()
    {
        SaveCurrentSessionTime();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene("UIScene");
    }

    private void UpdatePlayTimeUI()
    {
        if (playTimeText == null) return;

        int minutes = (int)(elapsedTime / 60f);
        int seconds = (int)(elapsedTime % 60f);
        int hundredths = (int)((elapsedTime * 100f) % 100);

        playTimeText.text = $"Time Played: {minutes:D2}:{seconds:D2}.{hundredths:D2}";
    }

    private void SaveCurrentSessionTime()
    {
        int gameCount = PlayerPrefs.GetInt(PlayerPrefGameCountKey, 0) + 1;
        PlayerPrefs.SetInt(PlayerPrefGameCountKey, gameCount);

        int minutes = (int)(elapsedTime / 60f);
        int seconds = (int)(elapsedTime % 60f);
        string sessionTimeString = $"{minutes:D2}.{seconds:D2}";

        string savedTimes = PlayerPrefs.GetString(PlayerPrefPlayTimesKey, "");

        string newEntry = $"Game No {gameCount}: {sessionTimeString}";

        if (string.IsNullOrEmpty(savedTimes))
            savedTimes = newEntry;
        else
            savedTimes = $"{savedTimes}\n{newEntry}";

        PlayerPrefs.SetString(PlayerPrefPlayTimesKey, savedTimes);
        PlayerPrefs.Save();

        Debug.Log("Session time saved: " + newEntry);

        // Reset session timer for next game
        elapsedTime = 0f;
    }
    
    private void OnEnable()
    {
        LoadSettingsToUI();
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SettingsChanged += LoadSettingsToUI;
    }

    private void OnDisable()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SettingsChanged -= LoadSettingsToUI;
    }

    void LoadSettingsToUI()
    {
        if (SettingsManager.Instance == null)
        {
            Debug.LogWarning("SettingsManager instance missing!");
            return;
        }
        if (soundVolumeSlider != null)
            soundVolumeSlider.SetValueWithoutNotify(SettingsManager.Instance.SoundVolume);
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.SetValueWithoutNotify(SettingsManager.Instance.MouseSensitivity);
    }

    public void OnSoundVolumeChanged()
    {
        SettingsManager.Instance.SetSoundVolume(soundVolumeSlider.value);
    }

    public void OnMouseSensitivityChanged()
    {
        SettingsManager.Instance.SetMouseSensitivity(mouseSensitivitySlider.value);
    }

    public void OnDefaultButtonClicked()
    {
        SettingsManager.Instance.ResetDefaults();
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}
