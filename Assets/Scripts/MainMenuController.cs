using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject controlsPanel;
    public GameObject optionsPanel;

    public Slider soundVolumeSlider;
    public Slider mouseSensitivitySlider;
    public MouseLook mouseLook;

    private float defaultVolume = 0.75f;
    private float defaultSensitivity = 50f;

    void Start()
    {
        soundVolumeSlider.value = defaultVolume;
        mouseSensitivitySlider.value = defaultSensitivity;
        ShowMenu();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnNewGameClicked()
    {
        Debug.Log("New Game clicked");
        SceneManager.LoadScene("SampleScene"); 
    }

    // public void OnContinueClicked()
    // {
    //     Debug.Log("Continue clicked");
    //     // Load gameplay scene, then load save later
    //     SceneManager.LoadScene("SampleScene"); // Replace accordingly
    // }

    public void OnControlsClicked() {
        ShowControls();
    }

    public void OnOptionsClicked() {
        ShowOptions();
    }

    public void OnBackClicked() {
        ShowMenu();
    }

    public void OnExitClicked()
    {
        Debug.Log("Exit clicked");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    void ShowMenu()
    {
        menuPanel.SetActive(true);
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    void ShowControls()
    {
        menuPanel.SetActive(false);
        controlsPanel.SetActive(true);
        optionsPanel.SetActive(false);
    }

    void ShowOptions()
    {
        menuPanel.SetActive(false);
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    private void OnEnable()
    {
        LoadSettingsToUI();
        SettingsManager.Instance.SettingsChanged += LoadSettingsToUI;
    }

    private void OnDisable()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SettingsChanged -= LoadSettingsToUI;
    }

    void LoadSettingsToUI()
    {
        if (SettingsManager.Instance == null) return;
        if (soundVolumeSlider != null)
            soundVolumeSlider.SetValueWithoutNotify(SettingsManager.Instance.SoundVolume);
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.SetValueWithoutNotify(SettingsManager.Instance.MouseSensitivity);
    }

    public void OnSoundVolumeChanged()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetSoundVolume(soundVolumeSlider.value);
    }

    public void OnMouseSensitivityChanged()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.SetMouseSensitivity(mouseSensitivitySlider.value);
    }

    public void OnDefaultButtonClicked()
    {
        SettingsManager.Instance.ResetDefaults();
    }
}
