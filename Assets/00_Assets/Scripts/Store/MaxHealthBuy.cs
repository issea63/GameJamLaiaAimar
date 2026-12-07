using UnityEngine;

public class MaxHealthBuy : BuyItemButton
{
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
        health = PlayerHealth.Instance;
        BoostCanvas.Instance.UpdateText(2, "<b>Max Health: </b> " + health.maxHealth);
        boostText.text = ("<b>Max Health + </b>" + boostAmount.ToString("F2"));
    }
}