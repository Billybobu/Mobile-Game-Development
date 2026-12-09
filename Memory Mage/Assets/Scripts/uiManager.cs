using UnityEngine;
using UnityEngine.UI;

public class uiManager : MonoBehaviour
{
    public playerHealth playerHealth;
    public enemySpawner enemySpawner;

    public Slider playerHealthBar;
    public Slider enemyHealthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerHealthBar.value = playerHealth.currentHealth;
        enemyHealthBar.maxValue = enemySpawner.enemy.maxHealth;
        enemyHealthBar.value = enemySpawner.enemy.currentHealth;
    }
}
