using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : Stats
{
    #region Singleton
    public static PlayerHealth Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    public float maxHealth = 100f;
    public float originalMaxHealth = 100f;
    public float originalCurrentHealth = 100f;
    [SerializeField]
    float currentHealth;
    PlayerHealthUI healthUI;

    public AudioSource hitSound;

    private void Start()
    {
        healthUI = GetComponent<PlayerHealthUI>();
        UpdateStat(ref currentHealth, maxHealth);
        healthUI.UpdateHealthBar(currentHealth, maxHealth);
    }
    public void TakeDamage(float damage)
    {
        UpdateStat(ref currentHealth, -damage);
        healthUI.UpdateHealthBar(currentHealth, maxHealth);
        hitSound.Play();
        if(currentHealth <= 0)
        {
            Die();
        }
    }
    public void Heal(float healAmount)
    {
        UpdateStat(ref currentHealth, healAmount);
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        if(healthUI != null)
        {
            healthUI.UpdateHealthBar(currentHealth, maxHealth);
        }
    }
    public void Die()
    {
        SceneManager.LoadScene("Lose");
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(healthUI == null)
        {
            healthUI = FindAnyObjectByType<PlayerHealthUI>();
        }
        Debug.Log($"Loaded scene: {scene.name} (mode: {mode})");
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            ResetStat(ref maxHealth, originalMaxHealth);
            ResetStat(ref currentHealth, originalCurrentHealth);
        }
    }
}