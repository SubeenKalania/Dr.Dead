using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private TextMeshProUGUI label;      // Gameplay TMP
    [SerializeField] private string labelName = "ScoreText"; // Fallback name to find

    private int apples;
    public int Score => apples;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        TryHookLabel();   // rebind label after every load
        UpdateUI();
    }

    private void TryHookLabel()
    {
        if (label == null)
        {
            var go = GameObject.Find(labelName);
            if (go) label = go.GetComponent<TextMeshProUGUI>();
        }
    }

    public void Add(int delta = 1)
    {
        apples = Mathf.Max(0, apples + delta);
        UpdateUI();
    }

    public void ResetScore()
    {
        apples = 0;
        UpdateUI();
    }

    public void SetLabel(TextMeshProUGUI newLabel) // optional manual bind
    {
        label = newLabel;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (label) label.SetText("{0}", apples);
    }
}
