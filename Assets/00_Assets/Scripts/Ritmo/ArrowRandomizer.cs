using System.Collections;
using UnityEngine;

public class ArrowRandomizer : MonoBehaviour
{
    public bool stop;
    public LeftArrowSpawner leftArrowSpawner;
    public RightArrowSpawner rightArrowSpawner;
    public UpArrowSpawner upArrowSpawner;
    public DownArrowSpawner downArrowSpawner;
    public BeatScroller beatScroller;
    [SerializeField] private float delay = 1f;
    private void Awake()
    {
        delay = 60 / beatScroller.beatTempo;
    }
    private IEnumerator Start()
    {
        while (!stop)
        {
            yield return new WaitForSeconds(delay);
            RandomizeArrow();
        }
    }

    public void RandomizeArrow()
    {
        int randomArrow = Random.Range(0, 4);

        switch (randomArrow)
        {
            case 0: leftArrowSpawner.SpawnLeftArrow(); break;
            case 1: rightArrowSpawner.SpawnRightArrow(); break;
            case 2: upArrowSpawner.SpawnUpArrow(); break;
            case 3: downArrowSpawner.SpawnDownArrow(); break;
        }
    }
}
