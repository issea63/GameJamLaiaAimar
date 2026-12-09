using UnityEngine;

public class StartLogic : MonoBehaviour
{
    private void Start()
    {
        transform.parent = FindAnyObjectByType<BeatScroller>().transform;
    }
}
