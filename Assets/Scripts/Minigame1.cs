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
    public Material normalMaterial;

    private bool MinigameReadyMaybe = false;
    private bool MinigameRunningMaybe = false;

    private void OnEnable()
    {
        
        MinigameReadyMaybe = true;
        MinigameRunningMaybe = false;

        
        if (buttonRenderer != null && redMaterial != null)
        {
            buttonRenderer.material = redMaterial;
        }

        
        if (simonSaysObject != null) simonSaysObject.SetActive(false);
        if (minigameCamera != null) minigameCamera.SetActive(false);

        Debug.Log("Minigame 1 selected! Button is now red. Click the button to start.");
    }

    private void Update()
    {
        
        if (MinigameReadyMaybe && !MinigameRunningMaybe)
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryClickButton();
            }
        }
    }

    private void TryClickButton()
    {
        
        Ray ray = playerCamera != null ?
            playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f)) :
            Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 5f))
        {
            
            if (buttonRenderer != null && hit.collider.gameObject == buttonRenderer.gameObject)
            {
                StartSimonSays();
            }
        }
    }

    private void StartSimonSays()
    {
        MinigameRunningMaybe = true;
        MinigameReadyMaybe = false;

        
        if (playerObject != null)
        {
            playerObject.SetActive(false); 
        }

        
        if (playerCamera != null) playerCamera.gameObject.SetActive(false);
        if (minigameCamera != null) minigameCamera.SetActive(true);

        
        if (simonSaysObject != null)
        {
            simonSaysObject.SetActive(true);
        }

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Simon Says minigame activated!");
    }

    
    public void EndMinigame()
    {
        
        if (minigameCamera != null) minigameCamera.SetActive(false);
        if (simonSaysObject != null) simonSaysObject.SetActive(false);

        
        if (playerCamera != null) playerCamera.gameObject.SetActive(true);
        if (playerObject != null) playerObject.SetActive(true);

        
        if (buttonRenderer != null && normalMaterial != null)
        {
            buttonRenderer.material = normalMaterial;
        }

        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        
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