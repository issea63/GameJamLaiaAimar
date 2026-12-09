using System.Collections;
using UnityEngine;

public class ArrowRandomizer : MonoBehaviour
{
    public LeftArrowSpawner leftArrowSpawner;
    public RightArrowSpawner rightArrowSpawner;
    public UpArrowSpawner upArrowSpawner;
    public DownArrowSpawner downArrowSpawner;

    private void Update()
    {
        
    }
    public void RandomizeArrow()
    {
        int randomArrow = Random.Range(0, 4);
        switch (randomArrow)
        {
            case 0:
                leftArrowSpawner.SpawnLeftArrow();
                break;
            case 1:
                rightArrowSpawner.SpawnRightArrow();
                break;
            case 2:
                upArrowSpawner.SpawnUpArrow();
                break;
            case 3:
                downArrowSpawner.SpawnDownArrow();
                break;
        }
    }
    public IEnumerator RandomizeArrowCoroutine(float delay)
    {
        RandomizeArrow();
        yield return new WaitForSeconds(delay);
    }
}
