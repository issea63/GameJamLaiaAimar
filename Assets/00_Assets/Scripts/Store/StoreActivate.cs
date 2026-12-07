using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoreActivate : MonoBehaviour
{
    public GameObject storeObj;
    private void Start()
    {
        storeObj = StorePersistence.Instance.gameObject;
        storeObj.SetActive(false);
    }
    public void ActivateStore()
    {
        if(SceneManager.GetActiveScene().name =="MainMenu")
        {
            return;
        }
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
}