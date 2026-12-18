using UnityEngine;

public class PlayerHealth : Health
{
    public override void Death()
    {
        base.Death();
        GetComponent<PlayerStates>().ChangeState(PlayerState.Dead);
    }
}
