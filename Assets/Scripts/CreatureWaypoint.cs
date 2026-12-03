using UnityEngine;

public class CreatureWaypoint : MonoBehaviour
{
    public enum WaypointType
    {
        Movement,
        Attack
    }

    public WaypointType type = WaypointType.Movement;
}