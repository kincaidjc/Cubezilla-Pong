using UnityEngine;

public class Goal : MonoBehaviour
{
    public enum ScoringSide
    {
        Player, AI
    }

    [SerializeField] private ScoringSide scoringSide;
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (scoringSide == ScoringSide.Player)
        {
            gameManager.AddPlayerScore();
        }
        else
        {
            gameManager.AddAiScore();
        }
    }
}
