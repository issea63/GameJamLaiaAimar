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
    public int maxNoteCount = 100;
    public int currentNoteCount = 0;
    [SerializeField]GameManager gameManager;
    [SerializeField] private float delay = 1f;
    private void Awake()
    {
        delay = 60 / beatScroller.beatTempo;
        maxNoteCount = Mathf.RoundToInt((gameManager.theMusic2.clip.length -3f) / delay);
        gameManager.totalNotes = maxNoteCount;
        currentNoteCount = 0;
    }
    private IEnumerator Start()
    {
        while(!stop)
        {
            if(gameManager.hasStarted)
            {
                yield return new WaitForSeconds(delay);
                RandomizeArrow();
            }
        }
    }

    public void RandomizeArrow()
    {
        currentNoteCount++;
        if (currentNoteCount >= maxNoteCount)
            stop = true;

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
