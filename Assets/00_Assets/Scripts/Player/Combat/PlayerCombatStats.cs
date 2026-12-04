using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCombatStats : Stats
{
    public float damage = 15f;
    public float cooldown = 1f;
    [SerializeField] float originalDamage = 8f;
    #region Singleton
    public static PlayerCombatStats Instance;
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
    private void Start()
    {
        ResetStat(ref damage, originalDamage);
        UpdateStat(ref cooldown, 0);
    }
    private void Update()
    {
        if(cooldown > 0)
        {
            UpdateStat(ref cooldown, -Time.deltaTime);
            if(cooldown < 0)
            {
                ResetStat(ref cooldown, 0);
            }
        }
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
        BoostCanvas.Instance.UpdateText(0, "Damage: " + damage);
        Debug.Log($"Loaded scene: {scene.name} (mode: {mode})");
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            ResetStat(ref damage, originalDamage);
            ResetStat(ref cooldown, 1f);
            BoostCanvas.Instance.UpdateText(3, "Damage: " + damage);
        }
    }
}
