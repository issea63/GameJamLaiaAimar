using UnityEngine;

public class SpeedBuy : BuyItemButton
{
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
}
