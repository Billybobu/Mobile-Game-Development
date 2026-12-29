using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class uiManager : MonoBehaviour
{
    public playerHealth playerHealth;
    public enemySpawner enemySpawner;
    public cardController cardController;
    public scoreManager scoreManager;

    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public TextMeshProUGUI currentTurnCount;
    public TextMeshProUGUI nextAttackCount;
    public TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerHealthBar.value = playerHealth.currentHealth;
        currentTurnCount.text = (cardController.totalTurns + 1).ToString();
        scoreText.text = "Score: " + scoreManager.score;
        if (enemySpawner.enemy != null)
        {
            enemyHealthBar.maxValue = enemySpawner.enemy.maxHealth;
            enemyHealthBar.value = enemySpawner.enemy.currentHealth;
            nextAttackCount.text = enemySpawner.enemy.turnCounter.ToString();
            if (enemySpawner.enemy.isPoisoned)
            {
                enemyHealthBar.fillRect.GetComponent<Image>().color = Color.magenta; // Change color to magenta when enemy is poisoned
            }
            else
            {
                enemyHealthBar.fillRect.GetComponent<Image>().color = Color.red; // Change color back to red when enemy is not poisoned
            }
        }
        if (playerHealth.shieldActive)
        {
            playerHealthBar.fillRect.GetComponent<Image>().color = Color.cyan; // Change color to cyan when shield is active
        }
        else
        {
            playerHealthBar.fillRect.GetComponent<Image>().color = Color.green; // Change color back to green when shield is not active
        }
    }
}
