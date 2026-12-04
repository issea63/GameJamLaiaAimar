using UnityEngine;

public class EnemyMovement : Stats
{
    public float speed = 2f;
    public float jumpForce = 3f;

    private void Start()
    {
        UpdateStat(ref speed, 0);
        UpdateStat(ref jumpForce, 0);
    }
}
