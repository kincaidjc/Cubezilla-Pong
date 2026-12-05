using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text playerScoreText;
    [SerializeField] private TMP_Text aiScoreText;
    [SerializeField] private GameCubezilla cubezilla;
    private int playerScore = 0;
    private int aiScore = 0;

    private void Start()
    {
        UpdateScoreDisplay();
    }

    public void AddPlayerScore()
    {
        playerScore += cubezilla.ScoreValue;

       UpdateScoreDisplay();
        cubezilla.ResetRound();
    }

    public void AddAiScore()
    {
        aiScore += cubezilla.ScoreValue;

        UpdateScoreDisplay();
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
    }

    public void AddAiBlockPoint()
    {
        aiScore++;
        UpdateScoreDisplay();
    }
}
