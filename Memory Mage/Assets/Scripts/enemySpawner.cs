using UnityEngine;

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
            AttackPlayer();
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

    void AttackPlayer()
    {
        if (enemy != null)
        {
            playerHealth.currentHealth -= enemy.damage;
            Debug.Log("Player takes " + enemy.damage + " damage! Player health: " + playerHealth.currentHealth);
        }
    }
}
