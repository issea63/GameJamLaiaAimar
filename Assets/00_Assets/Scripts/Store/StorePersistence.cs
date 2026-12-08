using UnityEngine;
using UnityEngine.SceneManagement;

public class StorePersistence : MonoBehaviour
{
    #region Singleton
    public static StorePersistence Instance;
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
    private void Start()
    {
        gameObject.GetComponent<Canvas>().enabled = false;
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
            gameObject.GetComponent<Canvas>().enabled = false;
        }
        gameObject.GetComponent<Canvas>().enabled = false;
    }
}
