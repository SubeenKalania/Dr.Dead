using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class BombCollect : MonoBehaviour
{
    public bool startAtTop = true;   // spawn at top when enabled
    public float bottomMargin = 0f;  // extra distance below screen before respawn (0 = instant)

    Camera cam;
    Rigidbody2D rb;
    Collider2D col;
    SpriteRenderer sr;

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true; // bomb uses trigger
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        if (startAtTop && EnsureCamera()) RespawnAtTop();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // penalty (ScoreManager clamps to 0)
        ScoreManager.Instance?.Add(-20);

        if (EnsureCamera()) RespawnAtTop();
    }

    void Update()
    {
        if (!EnsureCamera() || sr == null) return;

        // World-space Y of the camera's bottom at this bomb's Z
        float z = cam.WorldToScreenPoint(transform.position).z;
        float worldBottom = cam.ScreenToWorldPoint(new Vector3(0, 0, z)).y;

        // Respawn as soon as the sprite's bottom edge leaves the screen
        // bottomMargin > 0 means "wait a bit below the screen"
        if (sr.bounds.min.y <= worldBottom - bottomMargin)
            RespawnAtTop();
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
    }

    bool EnsureCamera()
    {
        if (cam == null) cam = Camera.main;
        return cam != null;
    }
}
