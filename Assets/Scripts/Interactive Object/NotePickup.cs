using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class NotePickup : MonoBehaviour, IInteractable
{
    [Header("Color Hint Settings")]
    public Color[] hintColors; // e.g. red, blue, green, pink
    public string[] colorNames = { "Red", "Blue", "Green", "Pink" };

    [Header("Keypad Reference")]
    public KeypadInteract keypad; // Reference to access color sequence from KeypadInteract
    public MonoBehaviour[] playerControlScripts;
    public MouseLook mouseLook;

    [Header("UI References")]
    public GameObject noteUI;
    public TextMeshProUGUI noteUIText;

    // [Header("Task Manager")]
    // public TaskDirectHandler taskHandler; // Assign in inspector
    // public int taskIndex;

    private bool isNoteOpen = false;

    void Update()
    {
        // if (isNoteOpen && Input.GetKeyDown(KeyCode.Escape))
        // {
        //     CloseNoteUI();
        // }
    }

    public void OnCloseNoteButton()
    {
        CloseNoteUI();
    }

    public void Interact()
    {
        if (keypad == null)
        {
            Debug.LogWarning("NotePickup: Keypad reference not assigned!");
            return;
        }

        if (mouseLook != null)
            mouseLook.SetCursorLock(false);
        
        TaskDirectHandlers.Instance.RegisterInteraction(this.gameObject);

        // Access the randomized color sequence directly from KeypadInteract
        Color[] randomizedColorSequence = keypad.randomizedColorSequence;

        if (randomizedColorSequence == null || randomizedColorSequence.Length == 0)
        {
            Debug.LogWarning("NotePickup: No color sequence found from KeypadInteract!");
            return;
        }

        string noteMessage = BuildNoteMessage(randomizedColorSequence);
        ShowNoteUI(noteMessage);
    }

    private void ShowNoteUI(string message)
    {
        if (noteUI != null && noteUIText != null)
        {
            noteUIText.text = message;
            noteUI.SetActive(true);
            isNoteOpen = true;

            foreach (var script in playerControlScripts)
            {
                if (script != null)
                    script.enabled = false;
            }
        }
    }

    private void CloseNoteUI()
    {
        if (noteUI != null)
        {
            noteUI.SetActive(false);
            isNoteOpen = false;
            
            // if (taskHandler != null)
            // {
            //     taskHandler.RegisterInteraction(taskIndex);
            // }

            if (mouseLook != null)
                mouseLook.SetCursorLock(true);

            foreach (var script in playerControlScripts)
            {
                if (script != null)
                    script.enabled = true;
            }
        }
    }

    public string BuildNoteMessage(Color[] randomizedColorSequence)
    {
        if (randomizedColorSequence == null || randomizedColorSequence.Length == 0)
            return "No color sequence available.";

        List<string> colorSequenceNames = new List<string>();

        for (int i = 0; i < randomizedColorSequence.Length; i++)
        {
            int index = FindColorIndexWithTolerance(hintColors, randomizedColorSequence[i], 0.01f);
            if (index >= 0 && index < colorNames.Length)
                colorSequenceNames.Add(colorNames[index]);
            else
                colorSequenceNames.Add("UnknownColor");
        }
        string noteMessage = 
            $"Memo to: Housekeeping, 3rd Floor\n" +
            $"From: M. Singh, Housekeeping Manager\n" +
            $"Date: Oct 29\n" +
            $"Subject: Standard Room Cleaning, Special Order\n" +
            $"Team, a quick reminder on the new procedure. We have a special request from a long-term guest in 304. " +
            $"Pay special attention to the cleaning order in that room for the next few days. I've left some specific instructions.\n" +

            $"Toilets & high-risk: Start here. Use the {colorSequenceNames[0].ToLower()} cloth as always. " +
            $"But remember, the first pass needs to be done with the cloth from the old box.\n" +

            $"Mirrors & glass: Proceed to the mirrors, and for this guest, make sure to finish with the {colorSequenceNames[1].ToLower()} cloth. " +
            $"Do not use the usual rag.\n" +

            $"Desks & tables: Next, the furniture. Use the {colorSequenceNames[2].ToLower()} microfiber—only a single wipe on the surfaces.\n" +

            $"Washroom surfaces (sinks): Remember to use the {colorSequenceNames[3].ToLower()} cloth on the sink. " +
            $"Don't forget to use the new polish.\n" +

            $"General dusting: For the main room, all other dusting must be done with the second-oldest cloth we have.";

        return noteMessage;
    }

    // Helper method to find closest matching color index with a tolerance
    private int FindColorIndexWithTolerance(Color[] colorArray, Color targetColor, float tolerance)
    {
        for (int i = 0; i < colorArray.Length; i++)
        {
            if (AreColorsApproximatelyEqual(colorArray[i], targetColor, tolerance))
                return i;
        }
        return -1;
    }

    private bool AreColorsApproximatelyEqual(Color a, Color b, float tolerance)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
            Mathf.Abs(a.g - b.g) < tolerance &&
            Mathf.Abs(a.b - b.b) < tolerance &&
            Mathf.Abs(a.a - b.a) < tolerance;
    }
}