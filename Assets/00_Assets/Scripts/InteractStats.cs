using Unity.VisualScripting;
using UnityEngine;

public class InteractStats : Stats
{
    public float interactDistance;
    private void Start()
    {
        UpdateStat(ref interactDistance, 0);
    }
}
