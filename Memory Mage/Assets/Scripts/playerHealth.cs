using UnityEngine;

public class playerHealth : MonoBehaviour
{
    public scoreManager scoreManager;
    public sceneManager sceneManager;

    public float maxHealth = 100f;
    public float currentHealth;
    public bool shieldActive = false;
    public float shieldDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    void Die()
    {
        PlayerPrefs.SetInt("FinalScore", scoreManager.score);
        sceneManager.LoadGameOverScene();
    }
}
