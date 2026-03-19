using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TMP_Text scoreText;
    public GameObject gameOverScreen;
    public TMP_Text gameOverScoreText;
    public TMP_Text gameOverBestText;

    void Start()
    {
        playerScore = 0;
        scoreText.text = "0";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            AddScore(1);
    }

    public void AddScore(int amount)
    {
        playerScore += amount;
        scoreText.text = playerScore.ToString();
        Debug.Log("Score is now: " + playerScore);
    }

    public void GameOver()
    {
        if (gameOverScreen != null)
        {
            int best = PlayerPrefs.GetInt("BestScore", 0);
            if (playerScore > best)
            {
                PlayerPrefs.SetInt("BestScore", playerScore);
                best = playerScore;
            }
            if (gameOverScoreText != null)
                gameOverScoreText.text = "Score: " + playerScore;
            if (gameOverBestText != null)
                gameOverBestText.text = "Best: " + best;
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}