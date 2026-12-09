using UnityEngine;

public class spellManager : MonoBehaviour
{
    public enemySpawner enemySpawner;

    public float damageMultiplier = 1.0f; // Default damage multiplier

    public float fireDamage;
    public float frostDamage;
    public int frostTurnIncrease;
    public float acidDamage;
    public float acidDamageMultiplier;
    public float earthDamage;
    public float psychicDamage;

    public void CastFireSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= fireDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Fire spell cast! Enemy takes " + fireDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastFrostSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= frostDamage * damageMultiplier;
            enemySpawner.enemy.turnCounter += frostTurnIncrease; // Increase the enemy's turn counter by the specified amount
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Frost spell cast! Enemy takes " + frostDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastAcidSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= acidDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            damageMultiplier += acidDamageMultiplier; // Increase the damage multiplier by the specified amount
            Debug.Log("Acid spell cast! Enemy takes " + acidDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastEarthSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= earthDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Earth spell cast! Enemy takes " + earthDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastPsychicSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= psychicDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Psychic spell cast! Enemy takes " + psychicDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }
}
