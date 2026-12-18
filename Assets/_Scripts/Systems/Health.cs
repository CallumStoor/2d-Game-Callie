using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 10;

    [SerializeField] private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public void AddHealth(int value)
    {
        currentHealth = Mathf.Clamp(currentHealth + value, 0, maxHealth);
    }

    public void RemoveHealth(int value)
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
