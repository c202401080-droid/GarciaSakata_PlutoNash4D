using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class OnOff : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private GameObject targetObject;
    [SerializeField] private TMP_Text targetText;

    [Header("When Active (Checked)")]
    [SerializeField] private string activeText = "ACTIVE";
    [SerializeField] private Color activeColor = Color.green;

    [Header("When Inactive (Unchecked)")]
    [SerializeField] private string inactiveText = "INACTIVE";
    [SerializeField] private Color inactiveColor = Color.red;

    private bool hasInitialized;
    private bool lastActiveState;

    private void Awake()
    {
        if (targetText == null)
        {
            targetText = GetComponent<TMP_Text>();
        }

        RefreshState(force: true);
    }

    private void OnEnable()
    {
        RefreshState(force: true);
    }

    private void Update()
    {
        RefreshState(force: false);
    }

    public void RefreshState(bool force = false)
    {
        if (targetText == null) return;

        // activeInHierarchy is true only if the object AND all of its parent objects are active
        bool isActive = targetObject != null && targetObject.activeInHierarchy;

        if (!force && hasInitialized && isActive == lastActiveState)
        {
            return;
        }

        lastActiveState = isActive;
        hasInitialized = true;

        targetText.text = isActive ? activeText : inactiveText;
        targetText.color = isActive ? activeColor : inactiveColor;
    }
}