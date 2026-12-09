using UnityEngine;
using UnityEngine.InputSystem;

public class BeatScroller : MonoBehaviour
{
    public float beatTempo;

    public bool hasStarted;


    private void Start()
    {
        beatTempo = beatTempo / 60f;
    }
    private void Update()
    {
        if (!hasStarted)
        {
            /*if(Keyboard.current.anyKey.wasPressedThisFrame)
            {
                hasStarted = true;
            }*/
        }
        else
        {
            transform.position -= new Vector3(0, beatTempo * Time.deltaTime, 0f);
        }
    }
}
