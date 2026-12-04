using UnityEngine;
using UnityEngine.SceneManagement;

public class BoostFinalLevelProb : BoostStats
{
    public SceneLoadStats sceneLoadStats;
    private void Start()
    {
        boostAmount = .2f;
        sceneLoadStats = SceneLoadStats.Instance;
        textSet = ("Final Level Prob. + " + boostAmount*100 + "%");
    }
    public override void ApplyBoost()
    {
        base.ApplyBoost();
        boostAmount = .2f;
        UpdateStat(ref sceneLoadStats.finalLevelProb, boostAmount);
        boostAmount = 0;
        BoostCanvas.Instance.UpdateText(3, "<b>Final Level Chance:</b> " + sceneLoadStats.finalLevelProb * 100 + "%");
        gameObject.SetActive(false);
    }
}
