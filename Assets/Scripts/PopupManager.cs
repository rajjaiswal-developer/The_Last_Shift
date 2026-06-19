using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class PopupManager : MonoBehaviour
{
    public static PopupManager Instance;

    public GameObject popupUI;
    public TextMeshProUGUI popupText;
    public float popupDuration = 2f;

    private Coroutine currentCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (popupUI != null)
            popupUI.SetActive(false);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene Loaded: {scene.name}. Ensuring popupUI inactive.");

        if (popupUI != null && !popupUI.activeSelf)
            popupUI.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        Debug.Log($"PopupManager ShowMessage called with: {message}");

        if (popupText != null && popupUI != null)
        {
            popupText.text = message;
            popupUI.SetActive(true);

            if (currentCoroutine != null)
                StopCoroutine(currentCoroutine);

            currentCoroutine = StartCoroutine(HideAfterDelay());
        }
        else
        {
            Debug.LogWarning("Popup UI references missing!");
        }
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(popupDuration);
        popupUI.SetActive(false);
        currentCoroutine = null;
    }
}
