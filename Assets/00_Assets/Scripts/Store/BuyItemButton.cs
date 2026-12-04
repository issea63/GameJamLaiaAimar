using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuyItemButton : MonoBehaviour
{
    public float boostAmount = 1f;
    public float originalBoostAmount = 1f;
    public float boostAmountMultiplier = 1.3f;
    public int itemCost = 10;
    public float itemCostMultiplier = 1.3f;
    public bool isPurchased = false;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI boostText;
    public PointsSystem system;
    public void Start()
    {
        system = PointsSystem.Instance;
        costText.text = ("<b>Cost: </b>" + itemCost);
        costText = GetComponentInChildren<TextFinder>().GetComponent<TextMeshProUGUI>();
        UpdateBoostText();
    }
    public virtual void BuyItem()
    {
        if (system.points >= itemCost)
        {
            system.RemovePoints(itemCost);
            Debug.Log("Item purchased!");
            isPurchased = true;
            itemCost = Mathf.RoundToInt(itemCost * itemCostMultiplier);
            boostAmount *= boostAmountMultiplier;
            costText.text = ("<b>Cost: </b>" + itemCost);
        }
        else
        {
            Debug.Log("Not enough points to buy this item.");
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
        Debug.Log($"Loaded scene: {scene.name} (mode: {mode})");
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            boostAmount = originalBoostAmount;
            PointsSystem.Instance.ResetPoints();
        }
    }
    public virtual void UpdateBoostText()
    {
        //logic here
    }
}