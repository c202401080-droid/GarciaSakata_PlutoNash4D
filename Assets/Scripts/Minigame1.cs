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
    public MeshRenderer buttonRenderer;
    public Material redMaterial;
    public Material normalMaterial;

    [Header("Submarine")]
    [SerializeField] private GameObject submarineObject;

    [Header("Particle Effect")]
    [Tooltip("Drag the ParticleSystem to turn on when this GameObject is enabled.")]
    public ParticleSystem particleEffect;

    [Header("Lights & Flicker Animation")]
    [Tooltip("Add any number of Lights to disable when enabled and re-enable when EndMinigame runs.")]
    public Light[] lightsToDisable;

    [Tooltip("Drag the disabled Spot Light GameObject to turn on in OnEnable and off in EndMinigame.")]
    public GameObject spotLightObject;

    [Tooltip("Add any number of Animators that use the IsFlicker bool parameter.")]
    public Animator[] flickerAnimators;

    [Tooltip("How many seconds to play the flicker animation before turning the lights back on.")]
    public float flickerDuration = 1.0f;

    private bool MinigameReadyMaybe = false;
    private bool MinigameRunningMaybe = false;
    private bool _isEndingMinigame = false;

    private void Awake()
    {
        if (particleEffect != null)
        {
            particleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void OnEnable()
    {
        _isEndingMinigame = false;
        SetFlickerBool(false);

        if (spotLightObject != null)
        {
            spotLightObject.SetActive(true);
        }

        MinigameReadyMaybe = true;
        MinigameRunningMaybe = false;

        if (particleEffect != null)
        {
            particleEffect.Play();
        }

        SetLightsEnabled(false);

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
        if (_isEndingMinigame) return;
        _isEndingMinigame = true;

        StartCoroutine(EndMinigameRoutine());
    }

    private IEnumerator EndMinigameRoutine()
    {
        SetFlickerBool(true);

        if (flickerDuration > 0f)
        {
            yield return new WaitForSeconds(flickerDuration);
        }

        SetLightsEnabled(true);
        SetFlickerBool(false);

        if (particleEffect != null)
        {
            particleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (spotLightObject != null)
        {
            spotLightObject.SetActive(false);
        }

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

        _isEndingMinigame = false;
        gameObject.SetActive(false);

        Debug.Log("Minigame 1 and Simon Says closed. Player restored.");
    }

    private void SetFlickerBool(bool value)
    {
        if (flickerAnimators == null) return;

        foreach (Animator anim in flickerAnimators)
        {
            if (anim != null)
            {
                if (!anim.gameObject.activeInHierarchy)
                {
                    anim.gameObject.SetActive(true);
                }

                anim.enabled = true;
                anim.SetBool("IsFlicker", value);
            }
        }
    }

    private void SetLightsEnabled(bool enabled)
    {
        if (lightsToDisable == null) return;

        foreach (Light light in lightsToDisable)
        {
            if (light != null)
            {
                light.enabled = enabled;
            }
        }
    }
}