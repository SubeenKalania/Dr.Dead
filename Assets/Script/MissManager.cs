using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MissManager : MonoBehaviour
{
    public static MissManager I;

    [Header("Miss / Lives")]
    public int misses = 0;
    public int maxMisses = 6;
    public string deadSceneName = "DeadScene";

    [Header("UI (optional)")]
    public TextMeshProUGUI livesLabel;   // assign LivesText in Inspector
    public string livesTextName = "LivesText"; // fallback name if not assigned

    public int LivesRemaining => Mathf.Max(0, maxMisses - misses);

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
        TryHookLabel();
        UpdateUI();
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        // Re-hook TMP after scene changes (e.g., Game <-> DeadScene)
        TryHookLabel();
        UpdateUI();
    }

    void TryHookLabel()
    {
        if (!livesLabel)
        {
            var go = GameObject.Find(livesTextName);
            if (go) livesLabel = go.GetComponent<TextMeshProUGUI>();
        }
    }

    public void MissedOne()
    {
        misses++;
        UpdateUI();
        if (misses >= maxMisses)
        {
            // save the score for DeadScene
            int last = ScoreManager.Instance ? ScoreManager.Instance.Score : 0;
            PlayerPrefs.SetInt("LastScore", last);
            // (Best score can wait—we added it to the TODO)

            SceneManager.LoadScene(deadSceneName); // e.g. "DeadScene"
        }
    }

    // +1 life per first-aid: heal a miss first; if full, raise the max (6->7->8...)
    public void GainLife(int amount = 1)
    {
        for (int i = 0; i < amount; i++)
            if (misses > 0) misses--;
            else maxMisses++;
        UpdateUI();
    }

    public void ResetRun(int baseMax = 6)
    {
        maxMisses = baseMax;
        misses = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (livesLabel) livesLabel.SetText("{0}", LivesRemaining); // number only
    }
}
