using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Image playerHealthUi;
    [SerializeField] private PlayerHealth playerHealth;

    private void OnEnable()
    {
        InteractableEvents.instance.OnPlayerDamaged.AddListener(UpdateText);
    }
    private void OnDisable()
    {
        InteractableEvents.instance.OnPlayerDamaged.RemoveListener(UpdateText);
    }

    private void Start()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        playerHealthUi.fillAmount = playerHealth.GetHealthPercent();
    }
}
