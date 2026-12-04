using UnityEngine;
using UnityEngine.SceneManagement;

public class StoreActivate : MonoBehaviour
{
    #region Singleton
    public static StoreActivate Instance;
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
    public GameObject storeObj;
    private void Start()
    {
        storeObj.SetActive(false);
    }
    public void ActivateStore()
    {
        if (storeObj.activeSelf == true)
        {
            storeObj.SetActive(false);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            storeObj.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
        }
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
            storeObj.SetActive(false);
        }
        storeObj.SetActive(false);
    }
}