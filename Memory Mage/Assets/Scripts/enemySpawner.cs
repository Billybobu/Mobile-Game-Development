using UnityEngine;
using System.Collections;

public class enemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    public enemy enemy;
    public playerHealth playerHealth;
    public scoreManager scoreManager;
    public hapticFeedback hapticFeedback;
    public audioManager audioManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        if (enemy != null)
        {
            if (enemy.currentHealth <= 0)
            {
                StartCoroutine(KillEnemy());
            }
        }
        if (enemy != null)
        {
            if (enemy.turnCounter <= 0)
            {
                StartCoroutine(Attack());
                enemy.turnCounter = enemy.turnsToHit;
            }
        }
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyInstance = Instantiate(enemyPrefabs[randomIndex], transform.position, Quaternion.identity);
        enemy = enemyInstance.GetComponent<enemy>();
    }

    IEnumerator KillEnemy()
    {
        if (enemy != null)
        {
            scoreManager.enemyKillScore += enemy.killScore;
            enemy.Die();
            enemy = null;
            yield return new WaitForSeconds(1f); // Wait for 1 second before spawning a new enemy
            SpawnEnemy();
        }
    }

    IEnumerator Attack() 
    {
        if (enemy != null)
        {
            enemy.StartAttack();
            audioManager.PlaySFX(enemy.attack);
            yield return new WaitForSeconds(0.8f); // Wait for 0.8 seconds before applying damage
            hapticFeedback.LongVibration(); // Call the LongVibration method in the hapticFeedback script
            if (playerHealth.shieldActive)
            {
                audioManager.PlaySFX(audioManager.shieldBreak);
                enemy.currentHealth -= playerHealth.shieldDamage;
                Debug.Log("Player's shield breaks and deals " + playerHealth.shieldDamage + ". Enemy Health: " + enemy.currentHealth);
                playerHealth.shieldActive = false;
                playerHealth.shieldDamage = 0f;
            }
            else
            {
                playerHealth.currentHealth -= enemy.damage;
                Debug.Log("Player takes " + enemy.damage + " damage! Player health: " + playerHealth.currentHealth);
            }
        }
    }
}
