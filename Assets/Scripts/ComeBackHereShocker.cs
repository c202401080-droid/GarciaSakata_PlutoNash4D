using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ComeBackHereShocker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CreatureAI creatureAI;
    [SerializeField] private Animator buttonAnimator;
    [SerializeField] private TMP_Text cooldownText;

    [Header("Cooldown UI")]
    [SerializeField] private string readyLabel = "Ready";
    [SerializeField] private string cooldownFormat = "{0:0.0}s";
    [SerializeField] private Color readyColor = Color.green;
    [SerializeField] private Color cooldownColor = Color.red;

    [Header("Animation Settings")]
    [SerializeField] private string pressTriggerName = "Press";
    [SerializeField] private bool useMouseClick = true;

    private float cooldownRemaining;
    private int pressTriggerHash;

    public bool IsOnCooldown => cooldownRemaining > 0f;

    void Awake()
    {
        pressTriggerHash = Animator.StringToHash(pressTriggerName);

        if (buttonAnimator == null)
        {
            buttonAnimator = GetComponentInChildren<Animator>();
        }

        UpdateCooldownUI();
    }

    void Update()
    {
        if (cooldownRemaining > 0f)
        {
            cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
        }

        UpdateCooldownUI();
    }

    void OnMouseDown()
    {
        if (!useMouseClick) return;
        PressButton();
    }

    public void StartCooldown(float duration)
    {
        cooldownRemaining = Mathf.Max(cooldownRemaining, duration);
        UpdateCooldownUI();
    }

    public bool PressButton()
    {
        if (cooldownRemaining > 0f)
        {
            Debug.Log($"ComeBackHereShocker: Button on cooldown ({cooldownRemaining:F1}s left).");
            return false;
        }

        if (creatureAI == null)
        {
            Debug.LogWarning("ComeBackHereShocker: CreatureAI reference is missing.");
            return false;
        }

        bool shocked = creatureAI.EnterShockState();
        if (shocked)
        {
            if (buttonAnimator != null)
            {
                buttonAnimator.ResetTrigger(pressTriggerHash);
                buttonAnimator.SetTrigger(pressTriggerHash);
            }
            return true;
        }

        return false;
    }

    private void UpdateCooldownUI()
    {
        if (cooldownText == null) return;

        if (cooldownRemaining > 0f)
        {
            cooldownText.text = string.Format(cooldownFormat, cooldownRemaining);
            cooldownText.color = cooldownColor;
        }
        else
        {
            cooldownText.text = readyLabel;
            cooldownText.color = readyColor;
        }
    }
}