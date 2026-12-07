using UnityEngine;

public class DamageBuy : BuyItemButton
{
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
}