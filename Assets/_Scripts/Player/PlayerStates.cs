using UnityEngine;

public enum PlayerState
{
    Gameplay,
    Interacting,
    Dead
}

public class PlayerStates : MonoBehaviour
{
    private PlayerState currentState;

    public PlayerState GetPlayerState()
    {
        return currentState;
    }

    public void ChangeState(PlayerState state)
    {
        if (currentState != state) { return; }

        currentState = state;
    }
}
