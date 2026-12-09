using UnityEngine;

public class scoreManager : MonoBehaviour
{
    public cardController cardController;

    public int score = 0;
    public int enemyKillScore = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        score = (cardController.totalTurns * 10) + (cardController.totalMatches * 100) + enemyKillScore;
    }
}
