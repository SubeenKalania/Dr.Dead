using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class AppleCollect : MonoBehaviour
{
    public bool reuseSameApple = true;

    Camera cam;
    Rigidbody2D rb;
    Collider2D col;
    SpriteRenderer sr;          // <-- add at top

    bool wasOnScreen = false;

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
        sr = GetComponent<SpriteRenderer>();   // <-- add in Awake
    }

    void Update()
    {
        if (sr && sr.isVisible) wasOnScreen = true;

        if (!EnsureCamera()) return;

        // World-space Y of the camera's bottom at this Z
        float z = cam.WorldToScreenPoint(transform.position).z;
        float worldBottom = cam.ScreenToWorldPoint(new Vector3(0, 0, z)).y;

        // Trigger as soon as the bottom of the sprite leaves the screen
        if (wasOnScreen && sr && sr.bounds.min.y <= worldBottom)
        {
            MissManager.I?.MissedOne();
            RespawnAtTop();
            wasOnScreen = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        ScoreManager.Instance?.Add(1);
        if (reuseSameApple)
        {
            if (!EnsureCamera()) return;
            RespawnAtTop();
        }
        else Destroy(gameObject);
    }

    void RespawnAtTop()
    {
        if (!EnsureCamera()) return;

        float z = cam.WorldToScreenPoint(transform.position).z;
        Vector3 tl = cam.ScreenToWorldPoint(new Vector3(0, Screen.height, z));
        Vector3 tr = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, z));
        float x = Random.Range(tl.x, tr.x);

        transform.position = new Vector3(x, tl.y, transform.position.z);
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        wasOnScreen = false;
    }

    bool EnsureCamera()
    {
        if (cam == null) cam = Camera.main;
        return cam != null;
    }
}
