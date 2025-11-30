using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public HealthBarController healthUI;

    void Start()
    {
        currentHealth = maxHealth;
        float normalized = (float)currentHealth / maxHealth;
        healthUI.SetHealth(normalized);
    }

    public void TakeDamage(int amount)
    {
        float oldValue = (float)currentHealth / maxHealth;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        float newValue = (float)currentHealth / maxHealth;

        healthUI.SetHealth(newValue);

        healthUI.AnimateDamage(oldValue, newValue);
    }

    public void Heal(int amount)
    {
        float oldValue = (float)currentHealth / maxHealth;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        float newValue = (float)currentHealth / maxHealth;

        healthUI.AnimateHeal(oldValue, newValue);
    }
}
