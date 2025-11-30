using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    [Header("UI Bars")]
    public Image mainBar;
    public Image healBar;
    public Image damageBar;

    [Header("Speed")]
    public float healSpeed = 1.2f;
    public float damageSpeed = 1.2f;

    Coroutine healRoutine;
    Coroutine damageRoutine;

    public void SetHealth(float normalizedValue)
    {
        normalizedValue = Mathf.Clamp01(normalizedValue);
        mainBar.fillAmount = normalizedValue;
    }

    // Heal Animation
    public void AnimateHeal(float oldValue, float newValue)
    {
        if (healRoutine != null)
            StopCoroutine(healRoutine);

        if (damageRoutine != null)
            StopCoroutine(damageRoutine);

        healRoutine = StartCoroutine(HealAnimation(oldValue, newValue));
    }

    private IEnumerator HealAnimation(float oldValue, float newValue)
    {
        healBar.fillAmount = oldValue;
        healBar.color = Color.green;

        while (healBar.fillAmount < newValue)
        {
            healBar.fillAmount += Time.deltaTime * healSpeed;
            if (healBar.fillAmount > newValue)
                healBar.fillAmount = newValue;
            yield return null;
        }

        while (mainBar.fillAmount < newValue)
        {
            mainBar.fillAmount += Time.deltaTime * healSpeed * 0.9f;
            if (mainBar.fillAmount > newValue)
                mainBar.fillAmount = newValue;
            yield return null;
        }

        healBar.fillAmount = mainBar.fillAmount;
    }

    // Damage Animation
    public void AnimateDamage(float oldValue, float newValue)
    {
        if (damageRoutine != null)
            StopCoroutine(damageRoutine);

        if (healRoutine != null)
            StopCoroutine(healRoutine);

        damageRoutine = StartCoroutine(DamageAnimation(oldValue, newValue));
    }

    private IEnumerator DamageAnimation(float oldValue, float newValue)
    {

        damageBar.fillAmount = oldValue;
        damageBar.color = Color.red;

        mainBar.fillAmount = newValue;

        while (damageBar.fillAmount > mainBar.fillAmount)
        {
            damageBar.fillAmount -= Time.deltaTime * damageSpeed;
            if (damageBar.fillAmount < mainBar.fillAmount)
                damageBar.fillAmount = mainBar.fillAmount;

            yield return null;
        }
    }
}
