using UnityEngine;

public class enemy : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public float damage;
    public int turnsToHit;
    public int turnCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (turnCounter >= turnsToHit)
        {
            Attack();
            turnCounter = 0;
        }
    }

    void Attack() 
    {
        float tempDamage = Random.Range(damage - 2, damage + 3);
        Debug.Log("Enemy attacks for " + tempDamage + " damage!");
    }

    public void Die()
    {
        Debug.Log("Enemy has died!");
        Destroy(gameObject);
    }
}
