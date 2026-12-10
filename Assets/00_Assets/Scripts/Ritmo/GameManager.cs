using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public AudioSource theMusic2;
    public AudioSource theMusic1;

    public bool startPlaying;

    public BeatScroller theBS;

    public int highScore;
    public static GameManager instance;
    public int currentScore;
    public int scorePerNote = 100;
    public int currentMultiplier;
    public int multiplierTracker;
    public int[] multiplierThresholds;
    public int scorePerGoodNote = 125;
    public int scorePerPerfectNote = 150;
    public float totalNotes;
    public float normalHits;
    public float goodHits;
    public float perfectHits;
    public float missedHits;

    public Text normalHitsText;
    public Text goodHitsText;
    public Text perfectHitsText;
    public Text missedHitsText;

    public Text percentHitText;
    public bool hasStarted;

    public Text rankText;
    public bool almostEnd;
    public bool endReached;
    public Text finalScoreText;

    public Text highScoreText;

    public Text scoreText;
    public Text multiText;
    public GameObject resultsScreen;
    private void Start()
    {
        hasStarted = false;
        endReached = false;
        instance = this;
        scoreText.text = "Score: 0";
        theMusic1.Play();
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            hasStarted = true;
            startPlaying = true;
            theBS.hasStarted = true;
            theMusic1.Stop();
            theMusic2.Play();
        }
    }
    public IEnumerator startRoutine()
    {
        theMusic1.Play();
        yield return new WaitForSeconds(theMusic1.clip.length);
        hasStarted = true;
        theMusic2.Play();
        theBS.hasStarted = true;
        startPlaying = true;
    }
    private void Update()
    {
        if(!startPlaying)
        {
            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                startPlaying = true;
                theBS.hasStarted = true;
                theMusic2.Play();
            }
        }
        else
        {
            if (!theMusic2.isPlaying && !resultsScreen.activeInHierarchy)
            {
                endReached = true;
                Results();
            }
        }
    }

    public void NoteHit()
    {
        Debug.Log("Hit on time");
        if(currentMultiplier - 1 < multiplierThresholds.Length)
        {
            multiplierTracker++;
            if(multiplierThresholds[currentMultiplier - 1] <= multiplierTracker)
            {
                currentMultiplier++;
                multiplierTracker = 0;
            }
        }
        //currentScore += scorePerNote * currentMultiplier;
        scoreText.text = "Score: " + currentScore;
        multiText.text = "Multiplier: " + currentMultiplier;
    }
    public void NormalHit()
    {
        currentScore += scorePerNote * currentMultiplier;
        NoteHit();
        normalHits++;
    }
    public void GoodHit()
    {
        currentScore += scorePerGoodNote * currentMultiplier;
        NoteHit();
        goodHits++;
    }
    public void PerfectHit()
    {
        currentScore += scorePerPerfectNote * currentMultiplier;
        NoteHit();
        perfectHits++;
    }
    public void NoteMissed()
    {
        Debug.Log("Missed");
        currentMultiplier = 1;
        multiplierTracker = 0;
        multiText.text = "Multiplier: " + currentMultiplier;
        missedHits++;
    }

    public void Results()
    {
        resultsScreen.SetActive(true);
        theMusic2.Stop();
        float totalHit = normalHits + goodHits + perfectHits;
        float percentHit = (totalHit / totalNotes) * 100f;
        normalHitsText.text =  normalHits.ToString();
        goodHitsText.text =  goodHits.ToString();
        perfectHitsText.text = perfectHits.ToString();
        missedHitsText.text = missedHits.ToString();
        percentHitText.text =  percentHit + "%";
        rankText.text = "Rank: " + GetRank(percentHit);
        finalScoreText.text = currentScore.ToString();
        if(currentScore > PlayerPrefs.GetInt("highScore"))
        {
            PlayerPrefs.SetInt("highScore", currentScore);
            
        }
        highScoreText.text = PlayerPrefs.GetInt("highScore").ToString();
        Debug.Log("Total Notes: " + totalNotes);
        Debug.Log("Normal Hits: " + normalHits);
        Debug.Log("Good Hits: " + goodHits);
        Debug.Log("Perfect Hits: " + perfectHits);
        Debug.Log("Missed Hits: " + missedHits);
        Debug.Log("Percent Hit: " + percentHit + "%");
    }

    private string GetRank(float percentHit)
    {
        if (percentHit >= 90)
            return "S";
        else if (percentHit >= 80)
            return "A";
        else if (percentHit >= 70)
            return "B";
        else if (percentHit >= 60)
            return "C";
        else
            return "D";
    }
}
