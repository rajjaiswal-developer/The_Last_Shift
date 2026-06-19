using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeypadInteract : MonoBehaviour, IInteractable
{
    [Header("Fuse Power Dependency")]
    public FuseBoxPower fuseBoxPower;
    public bool requirePower = true;

    [Header("UI Setup")]
    public GameObject keypadUI;
    public KeypadUIManager keypadManager;

    [Header("Random Code Settings")]
    public int codeLength = 4;
    public string codeChars = "0123456789";
    [HideInInspector] public string currentCode;
    public bool debugDisplayCode = false;

    private bool alreadyUnlocked = false;
    public MouseLook mouseLook;

    [Header("Random Color Hint Settings")]
    public Color[] hintColors;
    public GameObject cubePrefab; 
    public Transform[] cubeSpawnPoints; 

    [HideInInspector] public Color[] randomizedColorSequence; 
    [HideInInspector] public Dictionary<Color, int> colorToDigit; 

    void Start()
    {
        GenerateRandomCode();
        RandomizeColorSequence();
        SpawnColorCubes();
        if (keypadUI != null)
            keypadUI.SetActive(false);
    }

    void GenerateRandomCode()
    {
        System.Random rand = new System.Random();
        HashSet<char> uniqueDigits = new HashSet<char>();

        do
        {
            currentCode = "";
            uniqueDigits.Clear();

            for (int i = 0; i < codeLength; i++)
            {
                char randomChar = codeChars[rand.Next(codeChars.Length)];
                currentCode += randomChar;
                uniqueDigits.Add(randomChar);
            }

        } while (uniqueDigits.Count < 3);

        if (debugDisplayCode)
            Debug.Log($"Random Keypad Code Generated: {currentCode}");
    }

    /// Randomize color order for hint system
    void RandomizeColorSequence()
    {
        randomizedColorSequence = new Color[hintColors.Length];
        List<Color> colorPool = new List<Color>(hintColors);
        for (int i = 0; i < randomizedColorSequence.Length; i++)
        {
            int randIndex = Random.Range(0, colorPool.Count);
            randomizedColorSequence[i] = colorPool[randIndex];
            colorPool.RemoveAt(randIndex);
        }
    }

    void SpawnColorCubes()
    {
        colorToDigit = new Dictionary<Color, int>();

        List<Transform> availableSpawnPoints = new List<Transform>(cubeSpawnPoints);

        for (int i = 0; i < randomizedColorSequence.Length; i++)
        {
            Color c = randomizedColorSequence[i];
            int digit = int.Parse(currentCode[i].ToString());
            colorToDigit[c] = digit;

            if (availableSpawnPoints.Count == 0)
            {
                Debug.LogWarning("No more spawn points available.");
                break;
            }

            int spawnIndex = Random.Range(0, availableSpawnPoints.Count);
            Transform spawnPoint = availableSpawnPoints[spawnIndex];
            availableSpawnPoints.RemoveAt(spawnIndex);

            GameObject cube = Instantiate(cubePrefab, spawnPoint.position, spawnPoint.rotation);
            Renderer rend = cube.GetComponent<Renderer>();
            if (rend != null) rend.material.color = c;

            var text = cube.GetComponentInChildren<TMPro.TextMeshPro>();
            if (text != null) text.text = digit.ToString();
        }
    }

    public void Interact()
    {
        if (alreadyUnlocked)
            return;

        if (requirePower && (fuseBoxPower == null || !fuseBoxPower.powerOn))
        {
            PopupManager.Instance.ShowMessage("No Power!");
            return;
        }

        // Open keypad UI if not already open
        if (keypadUI != null)
        {
            // keypadUI.SetActive(true);
            if (keypadManager != null)
            {
                keypadManager.keypadObject = this;
                keypadManager.ClearInput();
                keypadManager.mouseLook = this.mouseLook;
                keypadManager.OpenKeypad(); 
            }
            
            // if (mouseLook != null)
            //     mouseLook.SetCursorLock(false);
        }
    }

    public bool ValidateCode(string input)
    {
        return input == currentCode;
    }

    public void OnDoorUnlocked()  // called once when correct code entered
    {
        alreadyUnlocked = true;

        gameObject.layer = LayerMask.NameToLayer("Default");
        
        PopupManager.Instance.ShowMessage("Door Unlocked");
    }
}
