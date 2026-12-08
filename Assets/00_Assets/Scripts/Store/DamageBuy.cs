using UnityEngine;
using UnityEngine.SceneManagement;

public class DamageBuy : BuyItemButton
{
    #region Singleton
    public static DamageBuy Instance;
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
    public int originalItemCost = 7;
    public float originalBoostAmount = 2f;

    public override void BuyItem()
    {
        base.BuyItem();
        if (isPurchased)
        {
            PlayerCombatStats player = PlayerCombatStats.Instance;
            player.UpdateStat(ref player.damage, boostAmount);
            isPurchased = false;
            boostText.text = ("<b>Damage + </b>" + boostAmount.ToString("F2"));
            BoostCanvas.Instance.UpdateText(0, "<b>Damage:</b> " + player.damage);
            boostAmount *= boostAmountMultiplier;
            UpdateBoostText();
        }
    }
    public override void UpdateBoostText()
    {
        boostText.text = ("<b>Damage + </b>" + boostAmount.ToString("F2"));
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