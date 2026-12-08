using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoreActivate : MonoBehaviour
{
    public Canvas storeObj;
    private void Start()
    {
        storeObj = StorePersistence.Instance.gameObject.GetComponent<Canvas>();
        storeObj.enabled = false;
    }
    public void ActivateStore()
    {
        if(SceneManager.GetActiveScene().name =="MainMenu")
        {
            return;
        }
        if (storeObj.enabled == true)
        {
            storeObj.enabled = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            storeObj.enabled = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}