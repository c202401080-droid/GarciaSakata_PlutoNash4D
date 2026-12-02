using UnityEngine;

public class RadarSweep3D : MonoBehaviour
{
    public float sweepSpeed = 90f; 

    void Update()
    {
        
        transform.Rotate(0f, 0f, -sweepSpeed * Time.deltaTime, Space.Self);
    }
}