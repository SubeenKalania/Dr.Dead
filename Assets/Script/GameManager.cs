using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Keeps track of the player's score and updates the UI. Assign a Text or
/// TextMeshProUGUI component to the `scoreText` field via the Inspector to
/// display the current score on screen. Other scripts (such as Apple.cs)
/// should call AddScore to increase the score when an apple is collected.
/// </summary>
public class GameManager : MonoBehaviour
{

    [Tooltip("UI Text component to display the score")]
    public Text scoreText;

    private int score = 0;

    private void Start()
    {
        UpdateScoreText();
    }

    /// <summary>
    /// Adds the specified amount to the score and updates the UI.
    /// </summary>
    /// <param name="amount">Amount to add to the score.</param>
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}