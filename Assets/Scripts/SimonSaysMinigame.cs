using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricalSimonPuzzle : MonoBehaviour
{
    [Header("Component References")]
    public List<MeshRenderer> displayCubes;    // Button Set 1 (Example / Display)
    public List<MeshRenderer> pressableCubes;  // Button Set 2 (Pressable buttons)
    public List<Animator> pressableAnimators;  // Animators for Button Set 2 (matches pressableCubes order)
    public List<MeshRenderer> progressLights;  // Lights 1, 2, 3 in the middle

    [Header("Controller Link")]
    [Tooltip("Drag the Minigame 1 GameObject here so the puzzle can talk to the controller.")]
    public Minigame1Controller minigameController;

    [Header("Materials")]
    public Material normalMaterial;      // Default dark/blue state
    public Material litMaterial;         // Color used when showing pattern
    public Material wrongMaterial;       // Red material for failure flash
    public Material successLightMat;     // Green material for solved progress lights

    [Header("Settings")]
    public int totalRounds = 3;            // Getting all 3 lights green wins
    public int sequenceLengthPerRound = 3; // How many cubes flash per round
    public float flashDuration = 0.6f;
    public float pauseBetweenFlashes = 0.4f;

    private List<int> currentPattern = new List<int>();
    private List<int> pressedButtons = new List<int>();
    private int playerInputIndex = 0;
    private int currentRound = 0;
    private bool isPlayingSequence = false;
    private bool puzzleFinished = false;
    private bool canInteract = false;

    void OnEnable()
    {
        StartPuzzle();
    }

    void Update()
    {
        // Listen for mouse clicks when the puzzle is active and not playing back the sequence
        if (canInteract && !isPlayingSequence && !puzzleFinished)
        {
            if (Input.GetMouseButtonDown(0))
            {
                CheckForCubeClick();
            }
        }
    }

    public void StartPuzzle()
    {
        currentRound = 0;
        puzzleFinished = false;
        RefreshPressedButtons();

        // Reset all progress lights to default/off
        foreach (var light in progressLights)
        {
            if (light != null) light.material = normalMaterial;
        }

        StartNewRound();
    }

    void StartNewRound()
    {
        RefreshPressedButtons();
        GeneratePattern();
        StartCoroutine(PlayPatternRoutine());
    }

    void GeneratePattern()
    {
        currentPattern.Clear();
        for (int i = 0; i < sequenceLengthPerRound; i++)
        {
            currentPattern.Add(Random.Range(0, displayCubes.Count));
        }
    }

    IEnumerator PlayPatternRoutine()
    {
        isPlayingSequence = true;
        canInteract = false;

        yield return new WaitForSeconds(1.0f);

        // Flash the pattern on Button Set 1 (Display)
        foreach (int index in currentPattern)
        {
            SoundManager.PlaySound(SoundType.GREENZAP);
            MeshRenderer targetCube = displayCubes[index];
            targetCube.material = litMaterial;
            yield return new WaitForSeconds(flashDuration);
            targetCube.material = normalMaterial;
            yield return new WaitForSeconds(pauseBetweenFlashes);
        }

        isPlayingSequence = false;
        canInteract = true;
    }

    void CheckForCubeClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            for (int i = 0; i < pressableCubes.Count; i++)
            {
                if (pressableCubes[i] != null && hit.collider.gameObject == pressableCubes[i].gameObject)
                {
                    OnPressableCubeClicked(i);
                    break;
                }
            }
        }
    }

    public void OnPressableCubeClicked(int clickedID)
    {
        if (isPlayingSequence || puzzleFinished) return;

        // Play the press animation using a trigger named "Press"
        if (clickedID >= 0 && clickedID < pressableAnimators.Count && pressableAnimators[clickedID] != null)
        {
            pressableAnimators[clickedID].SetTrigger("Press");
        }

        pressedButtons.Add(clickedID);

        // Verify if player clicked the correct cube in order
        if (currentPattern[playerInputIndex] == clickedID)
        {
            StartCoroutine(FlashSingleCube(pressableCubes[clickedID], litMaterial, 0.2f));
            playerInputIndex++;

            if (playerInputIndex >= currentPattern.Count)
            {
                canInteract = false;
                pressedButtons.Clear();
                progressLights[currentRound].material = successLightMat;
                currentRound++;

                Debug.Log($"Round {currentRound} Passed!");

                if (currentRound >= totalRounds)
                {
                    puzzleFinished = true;
                    Debug.Log("Puzzle Won! Waiting 2 seconds before closing...");

                    // Start the 2-second delay before finishing via the controller
                    StartCoroutine(WinDelayRoutine());
                }
                else
                {
                    Invoke("StartNewRound", 1.0f);
                }
            }
        }
        else
        {
            // Wrong input: Refresh pressed buttons, turn all display cubes red for 2 seconds, and restart round
            RefreshPressedButtons();
            StartCoroutine(HandleFailureRoutine());
        }
    }

    void RefreshPressedButtons()
    {
        playerInputIndex = 0;
        pressedButtons.Clear();
    }

    IEnumerator WinDelayRoutine()
    {
        // Wait for 2 seconds after winning before resetting everything
        yield return new WaitForSeconds(1.0f);

        if (minigameController != null)
        {
            minigameController.EndMinigame();
        }
        else
        {
            Debug.LogWarning("Minigame1Controller reference is missing on ElectricalSimonPuzzle!");
            gameObject.SetActive(false);
        }
    }

    IEnumerator HandleFailureRoutine()
    {
        isPlayingSequence = true;
        canInteract = false;

        foreach (var cube in displayCubes)
        {
            cube.material = wrongMaterial;
        }

        yield return new WaitForSeconds(2.0f);

        foreach (var cube in displayCubes)
        {
            cube.material = normalMaterial;
        }

        StartCoroutine(PlayPatternRoutine());
    }

    IEnumerator FlashSingleCube(MeshRenderer cube, Material flashMat, float duration)
    {
        Material originalMat = cube.material;
        cube.material = flashMat;
        yield return new WaitForSeconds(duration);
        cube.material = originalMat;
    }
}