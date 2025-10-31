using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Regeneration")]
    public float regenRate = 1f; // HP per second
    private float regenTimer = 0f;

    [Header("Damage Settings")]
    public float damagePerHit = 5f;

    [Header("UI Elements")]
    public Image healthFillImage;       // ? White bar fill image
    public TextMeshProUGUI healthText;  // ? TMP text showing HP (e.g. "HP: 95")

    // ? Event triggered when player dies (used by PlayerManager)
    public event Action OnDeath;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    void Update()
    {
        if (isDead || PlayerManager.gameOver)
            return;

        RegenerateHealth();
        UpdateUI();
    }

    private void RegenerateHealth()
    {
        if (currentHealth < maxHealth)
        {
            regenTimer += Time.deltaTime;
            if (regenTimer >= 1f)
            {
                currentHealth = Mathf.Min(maxHealth, currentHealth + regenRate);
                regenTimer = 0f;
            }
        }
    }

    private void UpdateUI()
    {
        if (healthFillImage != null)
        {
            float normalized = currentHealth / maxHealth;
            healthFillImage.fillAmount = Mathf.Lerp(healthFillImage.fillAmount, normalized, Time.deltaTime * 10f);
        }

        if (healthText != null)
            healthText.text = "HP: " + Mathf.RoundToInt(currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("[PlayerHealth] Player HP reached 0 — triggering death event.");
        OnDeath?.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            TakeDamage(damagePerHit);
        }
    }

    public bool IsAlive()
    {
        return !isDead && currentHealth > 0f;
    }
}