using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuyItemButton : MonoBehaviour
{
    public float boostAmount = 1f;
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
            costText.text = ("<b>Cost: </b>" + itemCost);
        }
        else
        {
            Debug.Log("Not enough points to buy this item.");
        }
    }
    public virtual void UpdateBoostText()
    {
        //logic here
    }
}