using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using EZCameraShake;

public class CreatureAI : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Shocked,
        Flee
    }

    [Header("AI Settings")]
    [SerializeField] private float checkInterval = 8f;
    [SerializeField] private Submarine submarineHP;
    [SerializeField] private Camera targetCamera;
    public MinigameManager minigameManager;

    [Header("Shock Settings")]
    [SerializeField] private ComeBackHereShocker shockButton;
    [SerializeField] private float shockDuration = 4f;
    [SerializeField] private float shockCooldown = 6f;

    [Header("Flee Settings")]
    [SerializeField] private float fleeSpeedMultiplier = 1.25f;

    [Header("Waypoint Movement")]
    [SerializeField] private CreatureWaypoint[] waypoints;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 4f;
    [SerializeField] private float reachThreshold = 0.25f;
    [SerializeField] private int nearestPoolSize = 3;

    [Header("Debug / Read-Only")]
    [SerializeField] private AIState currentState = AIState.Patrol;
    [SerializeField] private float shockTimer = 0f;

    private CreatureWaypoint currentTarget;
    private bool hasReachedTarget = true;

    private float timer;
    private bool isPaused = false;
    private GameObject playerCamObject;
    private bool previousPauseState = false;

    public AIState CurrentState => currentState;

    void Start()
    {
        timer = checkInterval;
        FindPlayerCam();
        PickRandomNearbyWaypoint();
    }

    void Update()
    {
        if (playerCamObject == null)
        {
            FindPlayerCam();
        }
        else
        {
            bool camIsActive = playerCamObject.activeInHierarchy;
            isPaused = !camIsActive;
        }

        if (isPaused != previousPauseState)
        {
            if (isPaused)
            {
                Debug.Log("Creature AI: Paused (PlayerCam is disabled)");
            }
            else
            {
                Debug.Log("Creature AI: Unpaused (PlayerCam is active)");
            }

            previousPauseState = isPaused;
        }

        if (isPaused) return;

        // 1. Shocked state: stay in place until shockTimer expires, then enter Flee
        if (currentState == AIState.Shocked)
        {
            shockTimer -= Time.deltaTime;

            if (shockTimer <= 0f)
            {
                EnterFleeState();
            }

            return;
        }

        // 2. Flee state: move to nearest movement waypoint, then return to Patrol on arrival
        if (currentState == AIState.Flee)
        {
            MoveTowardTarget(moveSpeed * fleeSpeedMultiplier);

            if (hasReachedTarget)
            {
                currentState = AIState.Patrol;
                timer = checkInterval;
                PickRandomNearbyWaypoint();
                Debug.Log("Creature AI: Reached flee waypoint, returning to Patrol.");
            }

            return;
        }

        // 3. Patrol state: normal waypoint movement and periodic re-roll
        MoveTowardTarget(moveSpeed);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PickRandomNearbyWaypoint();
            timer = checkInterval;
        }
    }

    public bool EnterShockState()
    {
        if (isPaused)
        {
            Debug.Log("Creature AI: Cannot shock while paused.");
            return false;
        }

        if (currentState == AIState.Shocked)
        {
            Debug.Log("Creature AI: Already shocked!");
            return false;
        }

        currentState = AIState.Shocked;
        shockTimer = shockDuration;
        hasReachedTarget = true;
        currentTarget = null;

        if (shockButton != null)
        {
            shockButton.StartCooldown(shockCooldown);
        }

        Debug.Log($"Creature AI: Shocked in place for {shockDuration}s! Button cooldown: {shockCooldown}s.");
        return true;
    }

    private void EnterFleeState()
    {
        CreatureWaypoint nearestMovement = waypoints?
            .Where(wp => wp != null && wp.type != CreatureWaypoint.WaypointType.Attack)
            .OrderBy(wp => Vector3.Distance(transform.position, wp.transform.position))
            .FirstOrDefault();

        if (nearestMovement == null)
        {
            currentState = AIState.Patrol;
            timer = checkInterval;
            PickRandomNearbyWaypoint();
            Debug.Log("Creature AI: No movement waypoint found for Flee, returning to Patrol.");
            return;
        }

        currentState = AIState.Flee;
        currentTarget = nearestMovement;
        hasReachedTarget = false;
        Debug.Log($"Creature AI: Entering Flee state -> moving to nearest movement waypoint {currentTarget.name}");
    }

    private void PickRandomNearbyWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        List<CreatureWaypoint> candidates = waypoints
            .Where(wp => wp != null && (waypoints.Length == 1 || wp != currentTarget))
            .OrderBy(wp => Vector3.Distance(transform.position, wp.transform.position))
            .ToList();

        if (candidates.Count == 0)
        {
            currentTarget = null;
            hasReachedTarget = true;
            return;
        }

        int poolCount = Mathf.Min(nearestPoolSize, candidates.Count);
        int randomIndex = Random.Range(0, poolCount);

        currentTarget = candidates[randomIndex];
        hasReachedTarget = false;

        Debug.Log($"Creature AI: Moving to {currentTarget.name} ({currentTarget.type})");
    }

    private void MoveTowardTarget(float speed)
    {
        if (currentTarget == null || hasReachedTarget) return;

        Vector3 targetPos = currentTarget.transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime
        );

        Vector3 direction = (targetPos - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, targetPos) <= reachThreshold)
        {
            hasReachedTarget = true;
            OnReachWaypoint(currentTarget);
        }
    }

    private void OnReachWaypoint(CreatureWaypoint waypoint)
    {
        if (waypoint == null) return;

        if (waypoint.type == CreatureWaypoint.WaypointType.Attack)
        {
            if (currentState == AIState.Shocked || currentState == AIState.Flee)
            {
                Debug.Log($"Creature AI: Blocked attack during {currentState}.");
                return;
            }

            TriggerAttack();
        }
        else
        {
            Debug.Log("Creature AI: Reached movement waypoint (no attack).");
        }
    }

    private void FindPlayerCam()
    {
        GameObject camObj = GameObject.FindWithTag("PlayerCam");
        if (camObj != null)
        {
            playerCamObject = camObj;
        }
    }

    private void TriggerAttack()
    {
        if (submarineHP != null)
        {
            submarineHP.SetHealth(-20f);
        }

        if (minigameManager != null)
        {
            minigameManager.ActivateRandomMinigame();
        }

        if (targetCamera != null)
        {
            if (EZCameraShake.CameraShaker.Instance != null)
            {
                EZCameraShake.CameraShaker.Instance.ShakeOnce(4f, 10f, 0.1f, 1.5f);
            }

            CameraShaker camScript = targetCamera.GetComponent<CameraShaker>();
            if (camScript != null)
            {
                StartCoroutine(FlashScriptRoutine(camScript, 1f));
            }
        }

        Debug.Log("Hit");
    }

    private IEnumerator FlashScriptRoutine(MonoBehaviour scriptToFlash, float duration)
    {
        scriptToFlash.enabled = true;
        yield return new WaitForSeconds(duration);
        scriptToFlash.enabled = false;
    }
}