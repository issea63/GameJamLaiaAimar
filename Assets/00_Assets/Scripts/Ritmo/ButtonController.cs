using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    public Sprite defaultImage;
    public Sprite pressedImage;

    public Key keyToPress;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void Update()
    {
        if(Keyboard.current[keyToPress].wasPressedThisFrame)
        {
            spriteRenderer.sprite = pressedImage;
        }
        if(Keyboard.current[keyToPress].wasReleasedThisFrame)
        {
            spriteRenderer.sprite = defaultImage;
        }
    }
}
