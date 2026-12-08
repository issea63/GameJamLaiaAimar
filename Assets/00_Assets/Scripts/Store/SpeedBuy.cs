using UnityEngine;
using UnityEngine.SceneManagement;

public class SpeedBuy : BuyItemButton
{
    #region Singleton
    public static SpeedBuy Instance;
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
    public int originalItemCost = 5;
    public float originalBoostAmount = 2f;

    public override void BuyItem()
    {
        base.BuyItem();
        if(isPurchased)
        {
            PlayerMovement player = PlayerMovement.Instance;
            player.UpdateStat(ref player.speed, boostAmount);
            isPurchased = false;
            boostText.text = ("<b>Speed + </b>" + boostAmount.ToString("F2"));
            BoostCanvas.Instance.UpdateText(1, "<b>Speed:</b> " + player.speed);
            boostAmount *= boostAmountMultiplier;
            UpdateBoostText();
        }
    }
    public override void UpdateBoostText()
    {
        boostText.text = ("<b>Speed + </b>" + boostAmount.ToString("F2"));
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
