using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;

    private float currentHealth;

    public RectTransform healthBar;

    private float startingWidth;

    public bool isDefeated = false;

    public HitEffect hitEffect;

    public CameraShake cameraShake;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            startingWidth = healthBar.sizeDelta.x;
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDefeated)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        Debug.Log(gameObject.name + " HP: " + currentHealth);

        // HIT FLASH
        if (hitEffect != null)
        {
            hitEffect.Flash();
        }

        // CAMERA SHAKE
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            float healthPercent = currentHealth / maxHealth;

            healthBar.sizeDelta = new Vector2(
                startingWidth * healthPercent,
                healthBar.sizeDelta.y
            );
        }
    }

    void Die()
    {
        if (isDefeated)
        {
            return;
        }

        isDefeated = true;

        Debug.Log(gameObject.name + " has been defeated!");
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}