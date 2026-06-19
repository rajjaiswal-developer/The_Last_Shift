using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    public float SoundVolume { get; private set; } = 0.75f;
    public float MouseSensitivity { get; private set; } = 100f;  

    public delegate void OnSettingsChanged();
    public event OnSettingsChanged SettingsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApplySettings();
    }

    public void SetSoundVolume(float volume)
    {
        SoundVolume = Mathf.Clamp01(volume);
        ApplySoundVolume();
        SettingsChanged?.Invoke();
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        MouseSensitivity = Mathf.Clamp(sensitivity, 10f, 100f);
        ApplyMouseSensitivity();
        SettingsChanged?.Invoke();
    }

    public void ResetDefaults()
    {
        SoundVolume = 0.75f;
        MouseSensitivity = 100f;
        ApplySettings();
        SettingsChanged?.Invoke();
    }

    void ApplySettings()
    {
        ApplySoundVolume();
        ApplyMouseSensitivity();
    }

    void ApplySoundVolume()
    {
        AudioListener.volume = SoundVolume;
    }

    void ApplyMouseSensitivity()
    {
        if (MouseLook.Instance != null)
            MouseLook.Instance.mouseSensitivity = MouseSensitivity;
    }
}
