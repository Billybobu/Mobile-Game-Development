using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    public enemy enemy;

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
            enemy.Die();
            enemy = null;
            SpawnEnemy();
        }
    }
}
