using UnityEngine;
using System.Collections;

public class spellManager : MonoBehaviour
{
    public enemySpawner enemySpawner;
    public playerHealth playerHealth;
    public hapticFeedback hapticFeedback;
    public cardController cardController;
    public audioManager audioManager;

    public float damageMultiplier = 1.0f; // Default damage multiplier

    public float fireDamage;
    public GameObject fireSpell;
    public float frostDamage;
    public int frostTurnIncrease;
    public GameObject frostSpell;
    public float acidDamage;
    public float acidDamageMultiplier;
    public GameObject acidSpell;
    public float earthDamage;
    public GameObject earthSpell;
    public float psychicDamage;
    public GameObject psychicSpell;
    public float vampDamage;
    public float vampHealAmount;
    public GameObject vampSpell;
    public float shieldDamage;
    public GameObject shieldSpell;
    public float poisonDamage;
    public float poisonTurns;
    public GameObject poisonSpell;
    public float healAmount;
    public GameObject healSpell;

    public void CastFireSpell()
    {
        StartCoroutine(FireSpell());
    }

    IEnumerator FireSpell()
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(fireSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.fire);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= fireDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Fire spell cast! Enemy takes " + fireDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            cardController.EndTurn();
        }
    }

    public void CastFrostSpell()
    {
        StartCoroutine(FrostSpell());
    }

    IEnumerator FrostSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(frostSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.frost);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= frostDamage * damageMultiplier;
            enemySpawner.enemy.turnCounter += frostTurnIncrease; // Increase the enemy's turn counter by the specified amount
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Frost spell cast! Enemy takes " + frostDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            cardController.EndTurn();
        }
    }

    public void CastAcidSpell()
    {
        StartCoroutine(AcidSpell());
    }

    IEnumerator AcidSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(acidSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.acid);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= acidDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            damageMultiplier += acidDamageMultiplier; // Increase the damage multiplier by the specified amount
            Debug.Log("Acid spell cast! Enemy takes " + acidDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            cardController.EndTurn();
        }
    }

    public void CastEarthSpell()
    {
        StartCoroutine(EarthSpell());
    }

    IEnumerator EarthSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(earthSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.earth);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= earthDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Earth spell cast! Enemy takes " + earthDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            cardController.EndTurn();
        }
    }

    public void CastPsychicSpell()
    {
        StartCoroutine(PsychicSpell());
    }

    IEnumerator PsychicSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(psychicSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.psychic);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= psychicDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Psychic spell cast! Enemy takes " + psychicDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            cardController.EndTurn();
        }
    }

    public void CastVampSpell()
    {
        StartCoroutine(VampSpell());
    }

    IEnumerator VampSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(vampSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.vamp);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            audioManager.PlaySFX(enemySpawner.enemy.hurt);
            enemySpawner.enemy.currentHealth -= vampDamage * damageMultiplier;
            float tempDamage = vampDamage * damageMultiplier;
            damageMultiplier = 1.0f; // Reset the damage multiplier after casting
            Debug.Log("Vampirism spell cast! Enemy takes " + tempDamage + " damage. Enemy health: " + enemySpawner.enemy.currentHealth);
            // Heal the player for a portion of the damage dealt
            float heal = tempDamage * vampHealAmount;
            playerHealth.currentHealth += heal;
            Debug.Log("Player heals for " + heal + " health.");
            cardController.EndTurn();
        }
    }

    public void CastShieldSpell()
    {
        StartCoroutine(ShieldSpell());
    }

    IEnumerator ShieldSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(shieldSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.shield);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            playerHealth.shieldActive = true;
            playerHealth.shieldDamage += shieldDamage;
            Debug.Log("Shield spell cast! Player takes no damage this turn.");
            cardController.EndTurn();
        }
    }

    public void CastPoisonSpell()
    {
        StartCoroutine(PoisonSpell());
    }

    IEnumerator PoisonSpell() 
    {
        if (enemySpawner.enemy != null)
        {
            Instantiate(poisonSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
            hapticFeedback.LongVibration();
            audioManager.PlaySFX(audioManager.poison);
            yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying damage
            enemySpawner.enemy.isPoisoned = true;
            enemySpawner.enemy.poisonDamage = poisonDamage;
            enemySpawner.enemy.poisonTurns = poisonTurns;
            Debug.Log("Poison spell cast! Enemy is poisoned for " + poisonTurns + " turns, taking " + poisonDamage + " damage per turn.");
            cardController.EndTurn();
        }
    }

    public void CastHealSpell()
    {
        StartCoroutine(HealSpell());
    }

    IEnumerator HealSpell() 
    {
        Instantiate(healSpell, enemySpawner.enemy.transform.position, Quaternion.identity);
        hapticFeedback.LongVibration();
        audioManager.PlaySFX(audioManager.heal);
        yield return new WaitForSeconds(1f); // Wait for 1 seconds before applying heal
        playerHealth.currentHealth += healAmount;
        Debug.Log("Heal spell cast! Player heals for " + healAmount + " health.");
        cardController.EndTurn();
    }
}
