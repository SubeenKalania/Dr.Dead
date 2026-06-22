using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject applePrefab;   // assign in Inspector (Tag = "Apple")
    public GameObject bombPrefab;    // assign in Inspector (Tag = "Bomb")
    public GameObject firstAidPrefab;   // assign FirstAid prefab (Tag = "FirstAid")
    public float spawnEvery = 1f;    // seconds
    public float spawnZ = 0f;        // Z plane to spawn on (0 for 2D)
    public int maxApples = 8;        // cap apples on screen (tweak as you like)
    public int firstAidRatio = 4;       // 1 first-aid per 4 apples
    public int firstAidScoreThreshold = 50; // start after score > 50

    Camera cam;
    float t;

    void Awake() { cam = Camera.main; }

    void Update()
    {
        t += Time.deltaTime;
        if (t >= spawnEvery)
        {
            TrySpawn();
            t = 0f;
        }
    }

    void TrySpawn()
    {
        int apples = CountChildrenWithTag("Apple");
        int bombs = CountChildrenWithTag("Bomb");
        int aids = CountChildrenWithTag("FirstAid");

        // Caps / ratios
        int allowedBombs = apples / 3;                 // 1 bomb per 3 apples
        int allowedAid = apples / firstAidRatio;     // 1 first-aid per N apples

        bool scoreAllowsBombs = (ScoreManager.Instance != null) && (ScoreManager.Instance.Score >= 40);
        bool canSpawnAid = (firstAidPrefab != null)
                           && (ScoreManager.Instance != null)
                           && (ScoreManager.Instance.Score > firstAidScoreThreshold)
                           && (aids < allowedAid);

        GameObject prefabToSpawn = null;

        // Hard cap apples first
        if (apples >= maxApples)
        {
            // still allow specials to maintain ratios if desired; otherwise just return
            if (scoreAllowsBombs && bombs < allowedBombs) prefabToSpawn = bombPrefab;
            else if (canSpawnAid) prefabToSpawn = firstAidPrefab;
            else return;
        }
        else
        {
            if (scoreAllowsBombs && bombs < allowedBombs) prefabToSpawn = bombPrefab;
            else if (canSpawnAid) prefabToSpawn = firstAidPrefab;
            else prefabToSpawn = applePrefab;
        }

        if (prefabToSpawn == null) return;

        float zDist = Mathf.Abs(spawnZ - cam.transform.position.z);
        Vector3 tl = cam.ScreenToWorldPoint(new Vector3(0f, Screen.height, zDist));
        Vector3 tr = cam.ScreenToWorldPoint(new Vector3(Screen.width, 0f, zDist));
        float x = Random.Range(tl.x, tr.x);
        Vector3 pos = new Vector3(x, tl.y, spawnZ);

        Instantiate(prefabToSpawn, pos, Quaternion.identity, transform);
    }

    int CountChildrenWithTag(string tagName)
    {
        int c = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.CompareTag(tagName)) c++;
        }
        return c;
    }

}
