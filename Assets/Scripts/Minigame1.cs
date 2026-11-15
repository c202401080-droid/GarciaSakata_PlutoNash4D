using UnityEngine;
using System.Collections;

public class Minigame1Controller : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the Player GameObject or Player Controller prefab here to disable it.")]
    public GameObject playerObject;

    [Tooltip("Drag the Camera component from your player here.")]
    public Camera playerCamera;

    [Header("Minigame Components")]
    [Tooltip("Drag the 'SimonSays' child GameObject here.")]
    public GameObject simonSaysObject;

    [Tooltip("Drag the 'Camera' child GameObject here.")]
    public GameObject minigameCamera;

    [Header("Button & Materials")]
    [Tooltip("Drag the MeshRenderer of the Button child here.")]

    [Header("Submarine")]
    [SerializeField] private GameObject submarineObject;

    public MeshRenderer buttonRenderer;
    public Material redMaterial;
    public Material normalMaterial; // Optional: original material to reset later

    private bool _isMinigameReady = false;
    private bool _isMinigameRunning = false;

    private void OnEnable()
    {
        // Called automatically when MinigameManager enables "Minigame 1"
        _isMinigameReady = true;
        _isMinigameRunning = false;

        // 1. Turn the button red
        if (buttonRenderer != null && redMaterial != null)
        {
            buttonRenderer.material = redMaterial;
        }

        // Ensure SimonSays and minigame camera start disabled until clicked
        if (simonSaysObject != null) simonSaysObject.SetActive(false);
        if (minigameCamera != null) minigameCamera.SetActive(false);

        Debug.Log("Minigame 1 selected! Button is now red. Click the button to start.");
    }

    private void Update()
    {
        // If Minigame 1 is active, waiting for the player to click the red button
        if (_isMinigameReady && !_isMinigameRunning)
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryClickButton();
            }
        }
    }

    private void TryClickButton()
    {
        // Raycast from the center of the screen (or mouse position) to check if the player clicked the button
        Ray ray = playerCamera != null ?
            playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f)) :
            Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 5f))
        {
            // Check if the object hit is our Button
            if (buttonRenderer != null && hit.collider.gameObject == buttonRenderer.gameObject)
            {
                StartSimonSays();
            }
        }
    }

    private void StartSimonSays()
    {
        _isMinigameRunning = true;
        _isMinigameReady = false;

        // 1. Disable the player prefab / controller
        if (playerObject != null)
        {
            playerObject.SetActive(false); // Or disable your movement script component here if preferred
        }

        // 2. Switch cameras (Turn off player cam, turn on minigame cam)
        if (playerCamera != null) playerCamera.gameObject.SetActive(false);
        if (minigameCamera != null) minigameCamera.SetActive(true);

        // 3. Enable the SimonSays game object (which holds your Simon Says script)
        if (simonSaysObject != null)
        {
            simonSaysObject.SetActive(true);
        }

        // Unlock and show cursor so the player can click the puzzle buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Simon Says minigame activated!");
    }

    // Called by ElectricalSimonPuzzle when the player wins
    public void EndMinigame()
    {
        // 1. Turn off minigame camera and SimonSays object
        if (minigameCamera != null) minigameCamera.SetActive(false);
        if (simonSaysObject != null) simonSaysObject.SetActive(false);

        // 2. Re-enable player camera and player object
        if (playerCamera != null) playerCamera.gameObject.SetActive(true);
        if (playerObject != null) playerObject.SetActive(true);

        // 3. Reset button material back to normal if assigned
        if (buttonRenderer != null && normalMaterial != null)
        {
            buttonRenderer.material = normalMaterial;
        }

        // 4. Re-lock and hide cursor for player movement
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 5. Turn off Minigame 1 itself
        gameObject.SetActive(false);

        if (submarineObject == null)
        {
            submarineObject = GameObject.Find("Level Manager");
        }

        if (submarineObject != null)
        {

            Submarine submarineHP = submarineObject.GetComponent<Submarine>();
            if (submarineHP != null)
            {
                submarineHP.SetHealth(25f);
                Debug.Log("+25");
            }
            else
            {
                Debug.LogWarning("Player (HP) script missing from the Submarine object!");
            }
        }
        else
        {
            Debug.LogWarning("Submarine object could not be found in the scene!");
        }

        Debug.Log("Minigame 1 and Simon Says closed. Player restored.");
    }
}