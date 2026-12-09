using UnityEngine;

public class spellManager : MonoBehaviour
{
    public enemySpawner enemySpawner;

    public float fireDamage;
    public float frostDamage;
    public float acidDamage;
    public float earthDamage;
    public float psychicDamage;

    public void CastFireSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= fireDamage;
            Debug.Log("Fire spell cast! Enemy takes " + fireDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastFrostSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= frostDamage;
            Debug.Log("Frost spell cast! Enemy takes " + frostDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastAcidSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= acidDamage;
            Debug.Log("Acid spell cast! Enemy takes " + acidDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastEarthSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= earthDamage;
            Debug.Log("Earth spell cast! Enemy takes " + earthDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }

    public void CastPsychicSpell()
    {
        if (enemySpawner.enemy != null)
        {
            enemySpawner.enemy.currentHealth -= psychicDamage;
            Debug.Log("Psychic spell cast! Enemy takes " + psychicDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
        }
    }
}
