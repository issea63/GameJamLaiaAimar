using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NoteObject : MonoBehaviour
{
    public bool canBePressed;
    public Key keyToPress;
    public GameObject hitEffect, goodEffect, perfectEffect, missEffect;
    private void Update()
    {
        if(Keyboard.current[keyToPress].wasPressedThisFrame)
        {
            if (canBePressed)
            {
                gameObject.SetActive(false);
                float distance = gameObject.transform.position.y;
                if (distance < 0.1f) // Perfect hit
                {
                    Debug.Log("Perfect Hit");
                    GameManager.instance.PerfectHit();
                    Instantiate(perfectEffect, transform.position, perfectEffect.transform.rotation);
                }
                else if (distance < 0.3f) // Good hit
                {
                    Debug.Log("Good Hit");
                    GameManager.instance.GoodHit();
                    Instantiate(goodEffect, transform.position, goodEffect.transform.rotation);
                }
                else // Normal hit
                {
                    Debug.Log("Normal Hit");
                    GameManager.instance.NormalHit();
                    Instantiate(hitEffect, transform.position, hitEffect.transform.rotation);
                }
            }
        }
        if (GameManager.instance.endReached) Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Activator"))
        {
            canBePressed = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (gameObject.activeSelf)
        {
            if (other.CompareTag("Activator"))
            {
                canBePressed = false;
                GameManager.instance.NoteMissed();
                Instantiate(missEffect, transform.position, missEffect.transform.rotation);
                Destroy(gameObject, 2f);
            }
        }
    }
}
