using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public int lives = 3;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    public GameObject gameOverPanel;
    public GameObject youWinPanel;

    public GameObject ball;
    public GameObject paddle;

    private int totalBricks;
    private Vector3 ballStartPosition;
    private Vector3 paddleStartPosition;

    void Awake()
    {
        Instance = this;
        score = 0;
        lives = 3;
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (youWinPanel != null)
            youWinPanel.SetActive(false);

        // Start positions save karo 👈
        if (ball != null)
            ballStartPosition = ball.transform.position;
        if (paddle != null)
            paddleStartPosition = paddle.transform.position;

        UpdateUI();
    }

    public void SetTotalBricks(int count)
    {
        totalBricks = count;
        Debug.Log("Total Bricks Set: " + totalBricks);
    }

    public void BrickDestroyed()
    {
        score += 10;
        totalBricks--;
        UpdateUI();
        AudioManager.Instance?.PlayBrick();

        if (totalBricks <= 0)
        {
            if (youWinPanel != null)
                youWinPanel.SetActive(true);
            AudioManager.Instance?.PlayWin();
            if (ball != null) ball.SetActive(false);
            if (paddle != null) paddle.SetActive(false);
            Time.timeScale = 0f;
        }
    }

    public void LostLife()
    {
        lives--;
        UpdateUI();
        AudioManager.Instance?.PlayLoseLife();

        if (lives <= 0)
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
            AudioManager.Instance?.PlayGameOver();
            if (ball != null) ball.SetActive(false);
            if (paddle != null) paddle.SetActive(false);
            Time.timeScale = 0f;
        }
        else
        {
            ResetBall();
        }
    }

    void ResetBall()
    {
        // Ball original position pe reset karo
        GameObject ballObj = GameObject.FindWithTag("Bouncyball");
        if (ballObj != null)
        {
            ballObj.transform.position = ballStartPosition; // 👈
            Rigidbody2D rb = ballObj.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

        // Paddle original position pe reset karo 👈
        if (paddle != null)
        {
            paddle.transform.position = paddleStartPosition;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score:" + score;
        if (livesText != null)
            livesText.text = "Lives:" + lives;
    }
}