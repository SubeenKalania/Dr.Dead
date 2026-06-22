using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DeadScreenUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;      // <- this will appear in Inspector
    public string gameSceneName = "MainScene";

    void Start()
    {
        int last = PlayerPrefs.GetInt("LastScore", 0);
        if (scoreText) scoreText.SetText("{0}", last);
    }

    public void OnReplay()
    {
        MissManager.I?.ResetRun(6);
        ScoreManager.Instance?.ResetScore();
        SceneManager.LoadScene(gameSceneName);
    }
}
