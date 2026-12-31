using UnityEngine;

public class PlayerHealth : Health
{
    private PlayerStates playerStates;

    private void Start()
    {
        currentHealth = maxHealth;
        playerStates = GetComponent<PlayerStates>();
    }

    public override void Death()
    {
        base.Death();
        playerStates.ChangeState(PlayerState.Dead);
        InteractableEvents.instance.OnPlayerDeath.Invoke();
        enabled = false;
    }

    public override void RemoveHealth(float value)
    {
        base.RemoveHealth(value);
        InteractableEvents.instance.OnPlayerDamaged.Invoke();
    }
}
