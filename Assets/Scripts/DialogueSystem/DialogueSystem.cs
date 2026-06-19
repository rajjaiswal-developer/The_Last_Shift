using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

public class DialogueSystem : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;
    public Transform choicesContainer;
    public Transform choiceBackground;
    public GameObject choiceButtonPrefab;

    public Button closeButton;
    public Button nextButton;

    public MouseLook mouseLook;

    private UnityAction<int> onChoiceSelected;
    private List<GameObject> currentChoiceButtons = new List<GameObject>();

    private Coroutine typingCoroutine;

    private string[] sentences;
    private int currentIndex = 0;

    void Start()
    {
        dialoguePanel.SetActive(false);
        nextButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);

        if (closeButton != null)
            closeButton.onClick.AddListener(EndDialogue);

        if (nextButton != null)
            nextButton.onClick.AddListener(DisplayNextSentence);
    }

    public void StartDialogue(string[] sentencesInput, string[] choices, UnityAction<int> callback)
    {
        dialoguePanel.SetActive(true);
        mouseLook.SetCursorLock(false);  

        UIManager.IsDialogueUIOpen = true;

        choiceBackground.gameObject.SetActive(false);

        onChoiceSelected = callback;
        ClearChoices();

        sentences = sentencesInput;
        currentIndex = 0;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeSentence(sentences[currentIndex]));

        // Manage Next and Close buttons visibility
        if (sentences.Length > 1)
        {
            nextButton.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(false);
        }
        else
        {
            nextButton.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }

        foreach (var btn in currentChoiceButtons)
            Destroy(btn);
        currentChoiceButtons.Clear();

        for (int i = 0; i < choices.Length; i++)
        {
            GameObject btnObj = Instantiate(choiceButtonPrefab, choicesContainer);
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = choices[i];
            int choiceIndex = i;
            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                onChoiceSelected?.Invoke(choiceIndex);
                EndDialogue();
            });
            currentChoiceButtons.Add(btnObj);
        }
    }

    public void StartSimpleDialogue(string text)
    {
        choiceBackground.gameObject.SetActive(true);
        StartDialogue(new string[] { text }, new string[0], null);
    }

    public void DisplayNextSentence()
    {
        currentIndex++;
        if (currentIndex >= sentences.Length)
        {
            EndDialogue();
            return;
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeSentence(sentences[currentIndex]));

        if (currentIndex == sentences.Length - 1)
        {
            nextButton.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.02f);
        }
    }

    public void EndDialogue()
    {
        ClearChoices();
        dialoguePanel.SetActive(false);

        UIManager.IsDialogueUIOpen = false; // Reset flag

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        nextButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);

        StartCoroutine(UpdateCursorLockAfterFrame());
    }

    private IEnumerator UpdateCursorLockAfterFrame()
    {
        yield return null; // wait 1 frame to allow UI state updates
        if (!UIManager.IsAnyUIOpen())
        {
            mouseLook.SetCursorLock(true);
        }
        else
        {
            mouseLook.SetCursorLock(false);
        }
    }

    void ClearChoices()
    {
        foreach (GameObject btn in currentChoiceButtons)
            Destroy(btn);
        currentChoiceButtons.Clear();
    }
}
