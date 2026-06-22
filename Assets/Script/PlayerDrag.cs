using UnityEngine;

public class PlayerDrag : MonoBehaviour
{
    [Tooltip("Must be the parent RectTransform that defines the box (e.g., Background/PlayArea).")]
    public RectTransform clampArea;   // <-- assign the parent (Skeleton must be a child)

    public float sensitivity = 1f;    // drag speed multiplier

    public RectTransform player;             // this RectTransform
    float minX, maxX, yLock;
    bool dragging;
    float lastLocalX;

    void Awake()
    {
        player = GetComponent<RectTransform>();

        // Safety: ensure the hierarchy is correct
        if (clampArea == null) clampArea = player.parent as RectTransform;
    }

    void Start()
    {
        yLock = player.anchoredPosition.y;
        ComputeBounds();
    }

    void OnRectTransformDimensionsChange() => ComputeBounds();

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            lastLocalX = ScreenToLocalX(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0)) dragging = false;

        if (dragging && Input.GetMouseButton(0))
        {
            float cur = ScreenToLocalX(Input.mousePosition);
            MoveByDelta(cur - lastLocalX);
            lastLocalX = cur;
        }
#endif
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                dragging = true;
                lastLocalX = ScreenToLocalX(t.position);
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) dragging = false;
            else if (dragging && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
            {
                float cur = ScreenToLocalX(t.position);
                MoveByDelta(cur - lastLocalX);
                lastLocalX = cur;
            }
        }
    }

    float ScreenToLocalX(Vector2 screen)
    {
        Vector2 local;
        var canvas = clampArea.GetComponentInParent<Canvas>();
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            clampArea, screen,
            canvas && canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out local);
        return local.x; // in clampArea's local space
    }

    void MoveByDelta(float deltaLocalX)
    {
        // anchoredPosition is in parent's (clampArea's) local space since player is a child
        float newX = Mathf.Clamp(player.anchoredPosition.x + deltaLocalX * sensitivity, minX, maxX);
        player.anchoredPosition = new Vector2(newX, yLock);
    }

    void ComputeBounds()
    {
        if(player == null)
            player = GetComponent<RectTransform>();


        // EXACT edges: parent width minus player's half width
        float areaHalf = clampArea.rect.width * 0.5f;
        float playerHalf = player.rect.width * 0.5f;

        minX = -areaHalf + playerHalf;   // touch left edge
        maxX = areaHalf - playerHalf;   // touch right edge
    }
}
