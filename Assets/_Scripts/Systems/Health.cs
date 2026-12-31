using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] protected float maxHealth = 10;

    [SerializeField] protected float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercent()
    {
        Debug.Log("Health Percent: " + currentHealth/maxHealth);
        return currentHealth / maxHealth;
    }

    public void AddHealth(float value)
    {
        currentHealth = Mathf.Clamp(currentHealth + value, 0, maxHealth);
    }

    public virtual void RemoveHealth(float value)
    {
        currentHealth = Mathf.Clamp(currentHealth - value, 0, maxHealth);

        if (currentHealth <= 0)
        {
            Death();
        }

        Debug.Log($" Damage: {value} Health: {currentHealth}");
    }

    public virtual void Death()
    {
        Debug.Log($"{gameObject.name} died");
    }
}
