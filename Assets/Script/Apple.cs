using UnityEngine;

public class Apple : MonoBehaviour
{
    public float lifetime = 5f; // seconds before auto-destroy

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Optional: also destroy when it goes off screen
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
