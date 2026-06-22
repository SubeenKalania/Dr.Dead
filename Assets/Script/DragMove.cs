using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DragMove : MonoBehaviour
{
    Camera cam;
    Rigidbody2D rb;
    float halfW;
    float targetX;
    bool hasInput;

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        var r = GetComponent<Renderer>();
        halfW = r ? r.bounds.extents.x : 0f;
    }

    void Update()
    {
        hasInput = false;
        float z = cam.WorldToScreenPoint(transform.position).z;

        if (Input.GetMouseButton(0))
        {
            var p = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, z));
            targetX = ClampX(p.x, z);
            hasInput = true;
        }
        else if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            var p = cam.ScreenToWorldPoint(new Vector3(t.position.x, t.position.y, z));
            targetX = ClampX(p.x, z);
            hasInput = true;
        }
    }

    void FixedUpdate()
    {
        if (hasInput)
            rb.MovePosition(new Vector2(targetX, rb.position.y));
    }

    float ClampX(float x, float z)
    {
        float left = cam.ScreenToWorldPoint(new Vector3(0, 0, z)).x + halfW;
        float right = cam.ScreenToWorldPoint(new Vector3(Screen.width, 0, z)).x - halfW;
        return Mathf.Clamp(x, left, right);
    }
}
