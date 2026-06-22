using UnityEngine;

public class CloudScroller : MonoBehaviour
{
    public float speed = 50f;     // movement speed in pixels/second
    public bool moveLeft = true;  // direction of cloud movement
    public float padding = 100f;  // how far off-screen before wrapping

    private RectTransform rectTransform;
    private float yLock;
    private float screenWidth;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        yLock = rectTransform.anchoredPosition.y;

        // width of the canvas in pixels
        screenWidth = rectTransform.parent.GetComponent<Canvas>().pixelRect.width;
    }

    void Update()
    {
        float dir = moveLeft ? -1f : 1f;

        // move cloud
        rectTransform.anchoredPosition += new Vector2(dir * speed * Time.deltaTime, 0f);

        // lock Y so it doesn't drift
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, yLock);

        // wrap when off screen
        if (moveLeft && rectTransform.anchoredPosition.x < -screenWidth / 2f - padding)
        {
            rectTransform.anchoredPosition = new Vector2(screenWidth / 2f + padding, yLock);
        }
        else if (!moveLeft && rectTransform.anchoredPosition.x > screenWidth / 2f + padding)
        {
            rectTransform.anchoredPosition = new Vector2(-screenWidth / 2f - padding, yLock);
        }
    }
}