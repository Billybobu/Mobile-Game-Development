using UnityEngine;

public class enemy : MonoBehaviour
{
    public Animator anim;

    public float maxHealth;
    public float currentHealth;
    public float damage;
    public int turnsToHit;
    public int turnCounter;
    public bool isPoisoned;
    public float poisonDamage;
    public float poisonTurns;
    public int killScore;
    public AudioClip attack;
    public AudioClip hurt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Die()
    {
        Debug.Log("Enemy has died!");
        Destroy(gameObject);
    }

    public void TakePoisonDamage() 
    {
        currentHealth -= poisonDamage;
        poisonTurns--;
        Debug.Log("Enemy takes " + poisonDamage + " poison damage! Enemy health: " + currentHealth);
        if (poisonTurns <= 0) 
        {
            isPoisoned = false;
            Debug.Log("Enemy is no longer poisoned.");
        }
    }

    public void StartAttack() 
    {
        anim.SetBool("isAttacking", true);
    }

    public void FinishAttack() 
    {
        anim.SetBool("isAttacking", false);
    }
}
