using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PointsSystem : MonoBehaviour
{
    #region Singleton
    public static PointsSystem Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    public int points;
    public int maxPoints;
    TextMeshProUGUI pointAmount;
    private void Start()
    {
        pointAmount = GetComponent<TextMeshProUGUI>();
        pointAmount.text = ("<b>Points: </b>" + points);
    }
    public void AddPoints(int pointsToAdd)
    {
        points += pointsToAdd;
        if (points > maxPoints)
        {
            points = maxPoints;
        }
        pointAmount.text = ("<b>Points: </b>" + points);
    }
    public void RemovePoints(int pointsToRemove)
    {
        points -= pointsToRemove;
        if (points < 0)
        {
            points = 0;
        }
        pointAmount.text = ("<b>Points: </b>" + points);
    }
    public void ResetPoints()
    {
        points = 10;
        pointAmount.text = ("<b>Points: </b>" + points);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Loaded scene: {scene.name} (mode: {mode})");
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            points = 10;
            pointAmount.text = ("<b>Points: </b>" + points);
        }
    }
}