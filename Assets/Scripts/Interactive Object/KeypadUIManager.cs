using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;


public class KeypadUIManager : MonoBehaviour
{
    [Header("References")]
    public KeypadInteract keypadObject;
    public TextMeshProUGUI displayText;

    [Header("Audio")]
    public AudioClip buttonSound;
    public AudioClip successSound;
    public AudioClip failSound;
    private AudioSource audioSource;

    [Header("Events")]
    public UnityEvent onCodeCorrect; 
    public UnityEvent onCodeIncorrect;
    [HideInInspector] public bool UIActive;

    public MouseLook mouseLook;
    private string currentInput = "";

    [Header("UI Buttons")]
    public GameObject firstButtonGameObject; 

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        ClearInput();
        gameObject.SetActive(false);
    }

    void Update()
    {
        // Keyboard input numbers, clear(C), enter(E)
        if (UIActive)
        {
            foreach (char c in Input.inputString)
            {
                if (char.IsDigit(c))
                    AppendCharacter(c.ToString());

                if (c == '\b') // backspace
                    RemoveLastCharacter();

                if (c == '\n' || c == '\r') // Enter key
                    CheckCode();

                if (c == 'c' || c == 'C') // Clear key
                    ClearInput();
            }
        }
    }

    public void PressButton(string value)
    {
        Play(buttonSound);

        if (value == "C")
        {
            ClearInput();
            return;
        }

        if (value == "E")
        {
            CheckCode();
            return;
        }

        AppendCharacter(value);
    }

    void AppendCharacter(string val)
    {
        if (currentInput.Length < keypadObject.codeLength)
        {
            currentInput += val;
            UpdateDisplay();
        }
    }

    void RemoveLastCharacter()
    {
        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            UpdateDisplay();
        }
    }

    void CheckCode()
    {
        if (keypadObject.ValidateCode(currentInput))
        {
            displayText.text = "GRANTED";
            Play(successSound);
            onCodeCorrect?.Invoke();
            keypadObject.OnDoorUnlocked();
            Invoke(nameof(CloseKeypad), 1.5f);
        }
        else
        {
            displayText.text = "DENIED";
            Play(failSound);
            onCodeIncorrect?.Invoke();
            currentInput = "";
        }
    }

    public void OpenKeypad()
    {
        gameObject.SetActive(true);
        UIActive = true;
        UIManager.IsKeypadUIOpen = true;

        mouseLook?.SetCursorLock(false); 

        EventSystem.current.SetSelectedGameObject(null);
        if (firstButtonGameObject != null)
            EventSystem.current.SetSelectedGameObject(firstButtonGameObject);
    }

    public void CloseKeypad()
    {
        if (mouseLook != null)
            mouseLook.SetCursorLock(true);

        // gameObject.SetActive(false);
        UIManager.IsKeypadUIOpen = false;
        ClearInput();
        UIActive = false;

        StartCoroutine(UpdateCursorLockAfterFrame());
    }

     private IEnumerator UpdateCursorLockAfterFrame()
    {
        yield return null; 
        gameObject.SetActive(false);
        if (!UIManager.IsAnyUIOpen())
            mouseLook?.SetCursorLock(true); 
        else
            mouseLook?.SetCursorLock(false);
    }

    public void ClearInput()
    {
        currentInput = "";
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        displayText.text = currentInput;
    }

    void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
