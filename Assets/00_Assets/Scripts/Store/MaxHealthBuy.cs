using UnityEngine;
using UnityEngine.SceneManagement;

public class MaxHealthBuy : BuyItemButton
{
    #region Singleton
    public static MaxHealthBuy Instance;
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
    public int originalItemCost = 10;
    public float originalBoostAmount = 20f;

    public PlayerHealth health;
    public override void BuyItem()
    {
        base.BuyItem();
        if (isPurchased)
        {
            health = PlayerHealth.Instance;
            health.UpdateStat(ref health.maxHealth, boostAmount);
            health.Heal(health.maxHealth);
            isPurchased = false;
            boostText.text = ("<b>Max Health + </b>" + boostAmount.ToString("F2"));
            BoostCanvas.Instance.UpdateText(2, "<b>Max Health: </b> " + health.maxHealth);
            boostAmount *= boostAmountMultiplier;
            UpdateBoostText();
        }
    }
    public override void UpdateBoostText()
    {
        BoostCanvas.Instance.UpdateText(2, "<b>Max Health: </b> " + health.maxHealth);
        boostText.text = ("<b>Max Health + </b>" + boostAmount.ToString("F2"));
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
        Debug.Log($"Loaded scene: {scene.name} (mode: {mode})");
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            boostAmount = originalBoostAmount;
            UpdateBoostText();
            itemCost = originalItemCost;
            costText.text = ("<b>Cost: </b>" + itemCost);
        }
    }
}