using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField]
    Image healthBarFill;
    public PlayerHealth playerCombatStats;
    private void Start()
    {
        if (healthBarFill == null)
        {
            if (healthBarFill == null) Debug.LogWarning("No hay barra de vida");
            healthBarFill = GameObject.Find("HealthBar").GetComponent<Image>();

            if(PlayerHealth.Instance == null)
            {
                GameObject playerMovementObject = new GameObject("PlayerCombatStats");
                playerCombatStats = playerMovementObject.AddComponent<PlayerHealth>();
            }
        }
        else
        {
            return;
        }
    }
    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }
        else
        {
            return;
        }
    }
}