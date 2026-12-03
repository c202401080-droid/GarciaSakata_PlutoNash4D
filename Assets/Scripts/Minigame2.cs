using UnityEngine;
using System.Collections;

public class Minigame2Controller : MonoBehaviour
{
    [System.Serializable]
    public struct ValveSetup
    {
        public GameObject valveObject;
        public Animator valveAnimator;
        public ParticleSystem smokeParticle;
    }

    [Header("Valves")]
    public ValveSetup valve1;
    public ValveSetup valve2;

    [Header("Lights")]
    [SerializeField] private GameObject toDisable;
    [SerializeField] private GameObject toEnable;

    [Header("Camera & Settings")]
    public Camera puzzleCamera;
    public float requiredHoldTime = 5f;
    public string rotatingBoolParam = "IsRotating";

    [Header("Submarine")]
    [SerializeField] private GameObject submarineObject;

    private ValveSetup activeValve;
    private float holdTimer = 0f;
    private bool isWon = false;

    private void OnEnable()
    {
        holdTimer = 0f;
        isWon = false;

        ApplyStartLightStates();

        SetSmokeActive(valve1.smokeParticle, false);
        SetSmokeActive(valve2.smokeParticle, false);

        activeValve = Random.Range(0, 2) == 0 ? valve1 : valve2;
        SetSmokeActive(activeValve.smokeParticle, true);
    }

    private void OnDisable()
    {
        SetSmokeActive(valve1.smokeParticle, false);
        SetSmokeActive(valve2.smokeParticle, false);

        if (activeValve.valveAnimator != null && !string.IsNullOrEmpty(rotatingBoolParam))
        {
            activeValve.valveAnimator.SetBool(rotatingBoolParam, false);
        }
    }

    private void Update()
    {
        if (isWon || activeValve.valveObject == null) return;

        bool isHoveringValve = Ugh(activeValve.valveObject);
        bool E = Input.GetKey(KeyCode.E);
        bool Rotate = isHoveringValve && E;

        if (activeValve.valveAnimator != null && !string.IsNullOrEmpty(rotatingBoolParam))
        {
            activeValve.valveAnimator.SetBool(rotatingBoolParam, Rotate);
        }

        if (Rotate)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= requiredHoldTime)
            {
                EndMinigame();
            }
        }
    }

    private bool Ugh(GameObject valveObj)
    {
        Camera cam = puzzleCamera != null ? puzzleCamera : Camera.main;
        if (cam == null) return false;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.collider.gameObject == valveObj || hit.collider.transform.IsChildOf(valveObj.transform);
        }

        return false;
    }

    private void SetSmokeActive(ParticleSystem smoke, bool active)
    {
        if (smoke == null) return;

        smoke.gameObject.SetActive(active);
        if (active)
        {
            smoke.Play();
        }
        else
        {
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void ApplyStartLightStates()
    {
        if (toDisable != null)
        {
            toDisable.SetActive(false);
        }

        if (toEnable != null)
        {
            toEnable.SetActive(true);
        }
    }

    private void ApplyEndLightStates()
    {
        if (toDisable != null)
        {
            toDisable.SetActive(true);
        }

        if (toEnable != null)
        {
            toEnable.SetActive(false);
        }
    }

    private void EndMinigame()
    {
        isWon = true;

        ApplyEndLightStates();

        if (activeValve.valveAnimator != null && !string.IsNullOrEmpty(rotatingBoolParam))
        {
            activeValve.valveAnimator.SetBool(rotatingBoolParam, false);
        }

        SetSmokeActive(activeValve.smokeParticle, false);

        if (submarineObject == null)
        {
            submarineObject = GameObject.Find("Level Manager");
        }

        Debug.Log("Minigame 2 won!");
        StartCoroutine(HealAndDisableRoutine());
    }

    private IEnumerator HealAndDisableRoutine()
    {
        if (submarineObject != null)
        {
            Submarine submarineHP = submarineObject.GetComponent<Submarine>();
            if (submarineHP != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSeconds(1f);
                    submarineHP.SetHealth(5f);
                }
            }
            else
            {
                Debug.LogWarning("Player (HP) script missing from the Submarine object!");
            }
        }

        gameObject.SetActive(false);
    }
}