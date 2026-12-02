using UnityEngine;

public class SubmarineSweepRadar : MonoBehaviour
{
    [Header("Sweep")]
    public Transform sweepPivot;                 // Assign SweepPivot (or leave empty for this)
    public float sweepSpeed = 90f;
    public bool clockwise = true;
    [Tooltip("Set to Vector3.up if your Sweep line points along local +Y, or Vector3.right if along local +X")]
    public Vector3 sweepLocalAxis = Vector3.up;
    [Tooltip("Fine-tune offset in degrees so sweepAngle matches your visual Sweep line")]
    public float sweepAngleOffsetDeg = 0f;

    [Header("World Tracking (Submarine Center)")]
    public Transform submarine;                  // Center reference
    public Transform creature;                   // Pufferfish / creature model
    public float maxRadarRangeWorld = 45.63482f; // Half of 91.26964 area width/depth
    public bool invertX = false;
    public bool invertZ = false;

    [Header("UI Reference Points & Ping")]
    public RectTransform pingParent;             // Parent that holds RedPing (e.g., Radar or BG)
    public RectTransform radarCenterPoint;       // Empty RectTransform placed at center of radar circle
    public RectTransform radarEdgePoint;         // Empty RectTransform placed on outer green circle edge
    public RectTransform redPingRect;            // Your red dot UI Image RectTransform
    public CanvasGroup redPingCanvasGroup;       // CanvasGroup on your red dot UI Image

    [Header("Sweep Touch & Trail Fade")]
    [Tooltip("Angle window (degrees) around the sweep line that counts as touching the red ping")]
    public float sweepTouchToleranceDeg = 5f;
    [Tooltip("How many degrees behind the sweep line the trail covers")]
    public float trailAngleWidthDeg = 45f;
    [Tooltip("Seconds to fade out completely once the trail has passed the red ping")]
    public float fadeOutSeconds = 0.5f;

    private Camera _uiCamera;
    private float _alpha = 0f;

    void Awake()
    {
        if (sweepPivot == null)
            sweepPivot = transform;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            _uiCamera = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;

        if (redPingCanvasGroup != null)
        {
            _alpha = 0f;
            redPingCanvasGroup.alpha = 0f;
            redPingCanvasGroup.blocksRaycasts = false;
            redPingCanvasGroup.interactable = false;
        }
    }

    void Update()
    {
        // 1. Rotate sweep
        if (sweepPivot != null)
        {
            float dir = clockwise ? -1f : 1f;
            sweepPivot.Rotate(0f, 0f, dir * sweepSpeed * Time.deltaTime, Space.Self);
        }

        if (submarine == null || creature == null || pingParent == null || redPingRect == null)
            return;

        // 2. Measure exact radar pixel radius from Center point to Edge point
        float pixelRadius = GetMeasuredPixelRadius();

        // 3. Creature offset relative to Submarine in world XZ
        Vector3 delta = creature.position - submarine.position;
        float x = invertX ? -delta.x : delta.x;
        float z = invertZ ? -delta.z : delta.z;

        float safeRange = Mathf.Max(0.01f, maxRadarRangeWorld);
        Vector2 norm = new Vector2(x / safeRange, z / safeRange);

        if (norm.magnitude > 1f)
            norm.Normalize();

        // 4. Convert radar-space offset into pingParent's local position
        Vector2 centerLocal = GetLocalPointInPingParent(radarCenterPoint);
        Vector2 targetLocal = centerLocal + (norm * pixelRadius);
        redPingRect.localPosition = new Vector3(targetLocal.x, targetLocal.y, 0f);

        // 5. Instant visibility on sweep touch -> visible through trail -> fade out after trail
        if (redPingCanvasGroup == null)
            return;

        Vector2 dirFromCenter = targetLocal - centerLocal;
        float pingAngle = Normalize180(Mathf.Atan2(dirFromCenter.y, dirFromCenter.x) * Mathf.Rad2Deg);
        float sweepAngle = GetCurrentSweepAngle();

        float angleDiff = Mathf.Abs(Mathf.DeltaAngle(sweepAngle, pingAngle));
        bool sweepLineTouchesPing = angleDiff <= sweepTouchToleranceDeg;

        float behindSweep = clockwise
            ? Normalize360(sweepAngle - pingAngle)
            : Normalize360(pingAngle - sweepAngle);

        bool insideTrail = trailAngleWidthDeg > 0.01f && behindSweep <= trailAngleWidthDeg;

        if (sweepLineTouchesPing)
        {
            // Instant full visibility the moment the sweep line touches the ping
            _alpha = 1f;
        }
        else if (insideTrail)
        {
            // Stay visible while the trail sweeps over the ping
            float trailT = behindSweep / Mathf.Max(0.01f, trailAngleWidthDeg);
            _alpha = Mathf.Lerp(1f, 0.35f, trailT);
        }
        else
        {
            // Trail has passed the ping -> fade out to 0
            float fadeSpeed = 1f / Mathf.Max(0.05f, fadeOutSeconds);
            _alpha = Mathf.MoveTowards(_alpha, 0f, fadeSpeed * Time.deltaTime);
        }

        redPingCanvasGroup.alpha = _alpha;
    }

    private float GetCurrentSweepAngle()
    {
        if (sweepPivot == null || pingParent == null)
            return 0f;

        Vector3 pivotOriginWorld = sweepPivot.position;
        Vector3 axisDir = sweepLocalAxis.sqrMagnitude > 0.0001f ? sweepLocalAxis.normalized : Vector3.up;
        Vector3 pivotAxisWorld = sweepPivot.TransformDirection(axisDir);

        Vector2 originLocal = WorldToPingParentLocal(pivotOriginWorld);
        Vector2 tipLocal = WorldToPingParentLocal(pivotOriginWorld + pivotAxisWorld);
        Vector2 dirLocal = tipLocal - originLocal;

        if (dirLocal.sqrMagnitude < 0.00001f)
            return Normalize180(sweepPivot.localEulerAngles.z + sweepAngleOffsetDeg);

        float angleDeg = Mathf.Atan2(dirLocal.y, dirLocal.x) * Mathf.Rad2Deg;
        return Normalize180(angleDeg + sweepAngleOffsetDeg);
    }

    private float GetMeasuredPixelRadius()
    {
        if (radarCenterPoint != null && radarEdgePoint != null)
        {
            Vector2 c = GetLocalPointInPingParent(radarCenterPoint);
            Vector2 e = GetLocalPointInPingParent(radarEdgePoint);
            float dist = Vector2.Distance(c, e);
            if (dist > 0.01f)
                return dist;
        }
        return 100f;
    }

    private Vector2 GetLocalPointInPingParent(Transform target)
    {
        if (target == null)
            return Vector2.zero;

        return WorldToPingParentLocal(target.position);
    }

    private Vector2 WorldToPingParentLocal(Vector3 worldPos)
    {
        Vector2 screenPt = RectTransformUtility.WorldToScreenPoint(_uiCamera, worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(pingParent, screenPt, _uiCamera, out Vector2 localPt);
        return localPt;
    }

    private float Normalize180(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle < -180f) angle += 360f;
        return angle;
    }

    private float Normalize360(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        return angle;
    }
}