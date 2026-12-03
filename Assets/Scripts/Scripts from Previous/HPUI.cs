using UnityEngine;
using UnityEngine.UI;

public class HPUI : MonoBehaviour
{
    public float Health;
    public float MaxHealth;

    [SerializeField]
    private Image healthBar;

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    public void SetHealth(float health)
    {
        Health = health;

        if (healthBar == null) return;

        healthBar.fillAmount = MaxHealth > 0f
            ? Mathf.Clamp01(Health / MaxHealth)
            : 0f;
    }
}