using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SCORE : MonoBehaviour
{
    public TMP_Text scoreText;      // Assign in Inspector (shows current score)
    public TMP_Text highScoreText;  // Assign in Inspector (shows high score on player death)

    private int score = 0;
    private float timer = 0f;
    private float scoreInterval = 0.1f; // increase score every 0.1 seconds
    private string highScoreKey;

    private bool isGameOver = false;

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        highScoreKey = "HighScore_" + sceneName;

        if (scoreText == null)
        {
            Debug.LogError("Score Text UI element is not assigned in the Inspector.");
        }
        else
        {
            scoreText.text = "Score: 0";
        }

        if (highScoreText != null)
        {
            highScoreText.gameObject.SetActive(false); // Hide high score at the start
        }
    }

    void Update()
    {
        if (isGameOver) return;  // Stop scoring when game is over

        timer += Time.deltaTime;

        if (timer >= scoreInterval)
        {
            score += 1; // increase score by 1 every 0.1 seconds
            timer = 0f;

            if (scoreText != null)
            {
                scoreText.text = "Score: " + score;
            }
        }
    }

    // Call this method when your player is destroyed
    public void OnPlayerDestroyed()
    {
        isGameOver = true; // stop score counting

        // Get saved high score (default 0)
        int savedHighScore = PlayerPrefs.GetInt(highScoreKey, 0);

        // Update if current score is higher
        if(score > savedHighScore)
        {
            PlayerPrefs.SetInt(highScoreKey, score);
            PlayerPrefs.Save();
            savedHighScore = score;
        }
        
        // Display high score UI
        if(highScoreText != null)
        {
            highScoreText.text = "High Score: " + savedHighScore;
            highScoreText.gameObject.SetActive(true);
        }
    }
}
