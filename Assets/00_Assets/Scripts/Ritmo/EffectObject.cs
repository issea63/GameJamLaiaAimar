using UnityEngine;

public class EffectObject : MonoBehaviour
{
    public float lifetime = 1f;

    private void Update()
    {
        Destroy(gameObject, lifetime);
    }
}
