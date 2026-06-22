// FirstAidCollect.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FirstAidCollect : MonoBehaviour
{
    Camera cam;
    Rigidbody2D rb;
    Collider2D col;

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // +1 life; if already full, increase the cap (6 -> 7 -> 8...)
        MissManager.I?.GainLife(1);

        // During scene transitions the camera may not exist yet
        if (!EnsureCamera()) return;
        RespawnAtTop();
    }

    void Update()
    {
        if (!EnsureCamera()) return; // camera was destroyed while switching scenes

        // If it falls off-screen, just recycle
        float z = cam.WorldToScreenPoint(transform.position).z;
        float bottom = cam.ScreenToWorldPoint(new Vector3(0, 0, z)).y - 0.5f;
        if (transform.position.y < bottom) RespawnAtTop();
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
