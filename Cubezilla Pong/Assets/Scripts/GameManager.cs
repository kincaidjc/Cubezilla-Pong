using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text playerScoreText;
    [SerializeField] private TMP_Text aiScoreText;
    [SerializeField] private GameCubezilla cubezilla;
    [SerializeField] private Paddle playerPaddle;
    [SerializeField] private Paddle aiPaddle;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject youWinText;
    [SerializeField] private GameObject youLoseText;
    private int winningScore = 15;
    private int playerScore = 0;
    private int aiScore = 0;

    private void Start()
    {
        gameOverUI.SetActive(false);
        UpdateScoreDisplay();
    }

    public void AddPlayerScore()
    {
        playerScore += cubezilla.ScoreValue;

       UpdateScoreDisplay();
        CheckForWinner();
        cubezilla.ResetRound();
    }

    public void AddAiScore()
    {
        aiScore += cubezilla.ScoreValue;

        UpdateScoreDisplay();
        CheckForWinner();
        cubezilla.ResetRound();
    }

    private void UpdateScoreDisplay()
    {
        playerScoreText.text = playerScore.ToString();
        aiScoreText.text = aiScore.ToString();
    }

    public void AddPlayerBlockPoint()
    {
        playerScore++;
        UpdateScoreDisplay();
        CheckForWinner();
    }

    public void AddAiBlockPoint()
    {
        aiScore++;
        UpdateScoreDisplay();
        CheckForWinner();
    }

    private void CheckForWinner()
    {
        if (playerScore >= winningScore)
        {
            EndGame(true);
        }
        else if (aiScore >= winningScore)
        {
            EndGame(false);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void EndGame(bool playerWon)
    {
        gameOverUI.SetActive(true);

        youWinText.SetActive(playerWon);
        youLoseText.SetActive(!playerWon);

        playerPaddle.StopMovement();
        aiPaddle.StopMovement();
        cubezilla.gameObject.SetActive(false);
    }
}
