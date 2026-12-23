using UnityEngine;
using System.Collections;

public class enemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    public enemy enemy;
    public playerHealth playerHealth;
    public scoreManager scoreManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        if (enemy.currentHealth <= 0)
        {
            KillEnemy();
        }
        if (enemy.turnCounter <= 0)
        {
            StartCoroutine(Attack());
            enemy.turnCounter = enemy.turnsToHit;
        }
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyInstance = Instantiate(enemyPrefabs[randomIndex], transform.position, Quaternion.identity);
        enemy = enemyInstance.GetComponent<enemy>();
    }

    void KillEnemy()
    {
        if (enemy != null)
        {
            scoreManager.enemyKillScore += enemy.killScore;
            enemy.Die();
            enemy = null;
            SpawnEnemy();
        }
    }

    IEnumerator Attack() 
    {
        enemy.StartAttack();
        yield return new WaitForSeconds(0.8f); // Wait for 0.8 seconds before applying damage
        if (playerHealth.shieldActive)
        {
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
