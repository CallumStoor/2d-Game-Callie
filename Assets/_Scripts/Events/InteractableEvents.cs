using UnityEngine;
using UnityEngine.Events;

public class InteractableEvents : MonoBehaviour
{
    public UnityEvent OnPlayerDamaged = new();
    public UnityEvent OnPlayerDeath = new();

    public static InteractableEvents instance;

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
