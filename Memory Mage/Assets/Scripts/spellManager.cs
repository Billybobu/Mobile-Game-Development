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
}
