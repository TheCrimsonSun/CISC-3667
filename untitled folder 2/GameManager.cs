using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int score;

    public void AddScore(float balloonSize)
    {
        // Smaller balloon → higher score
        int points = Mathf.RoundToInt(100 / balloonSize);
        Data.Instance.highScore += points;
        score += points;
        
        
        //setScore(score);
        UpdateScoreText();
    }

    public int getScore()
    {
        return score;
    }

    public void RestartLevel()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(0);
            Debug.Log("Game complete!");
    }

    private void UpdateScoreText()
    {
        
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
