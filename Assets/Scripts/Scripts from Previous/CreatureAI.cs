using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using EZCameraShake;

public class CreatureAI : MonoBehaviour
{
    [Header("AI Settings")]
    [SerializeField] private float checkInterval = 8f;
    [SerializeField] private Submarine submarineHP;
    [SerializeField] private Camera targetCamera;
    public MinigameManager minigameManager;

    [Header("Waypoint Movement")]
    [SerializeField] private CreatureWaypoint[] waypoints;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 4f;
    [SerializeField] private float reachThreshold = 0.25f;
    [SerializeField] private int nearestPoolSize = 3;

    private CreatureWaypoint currentTarget;
    private bool hasReachedTarget = true;

    private float timer;
    private bool isPaused = false;
    private GameObject playerCamObject;
    private bool previousPauseState = false;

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

        
        MoveTowardTarget();

        // Every 8 seconds, pick a new random nearby waypoint
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PickRandomNearbyWaypoint();
            timer = checkInterval;
        }
    }

    private void PickRandomNearbyWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Sort waypoints from closest to farthest, excluding the current waypoint (if there are others)
        List<CreatureWaypoint> candidates = waypoints
            .Where(wp => wp != null && (waypoints.Length == 1 || wp != currentTarget))
            .OrderBy(wp => Vector3.Distance(transform.position, wp.transform.position))
            .ToList();

        if (candidates.Count == 0) return;

        // Take the closest N waypoints and pick one randomly
        int poolCount = Mathf.Min(nearestPoolSize, candidates.Count);
        int randomIndex = Random.Range(0, poolCount);

        currentTarget = candidates[randomIndex];
        hasReachedTarget = false;

        Debug.Log($"Creature AI: Moving to {currentTarget.name} ({currentTarget.type})");
    }

    private void MoveTowardTarget()
    {
        if (currentTarget == null || hasReachedTarget) return;

        Vector3 targetPos = currentTarget.transform.position;

        // Move toward waypoint
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        // Rotate smoothly toward waypoint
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

        // Check if the creature touched/reached the waypoint
        if (Vector3.Distance(transform.position, targetPos) <= reachThreshold)
        {
            hasReachedTarget = true;
            OnReachWaypoint(currentTarget);
        }
    }

    private void OnReachWaypoint(CreatureWaypoint waypoint)
    {
        if (waypoint.type == CreatureWaypoint.WaypointType.Attack)
        {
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
        }

        if (targetCamera != null)
        {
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