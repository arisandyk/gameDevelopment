using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExampleScript : MonoBehaviour
{
    int enemyHealth = 100;

    private void Start()
    {
        PlayerAttack();
        Debug.Log("Enemy Health: " + enemyHealth);
        HealEnemy();
        Debug.Log("Enemy Health: " + enemyHealth); 
        PlayerAttack();
        Debug.Log("Enemy Health: " + enemyHealth);
    }

    void PlayerAttack()
    {
        for (int i = 0; i < 5; i++)
        {
            Debug.Log("Player Attack " + i);
            enemyHealth = enemyHealth - 10;
        }
    }

    void HealEnemy()
    {
        Debug.Log("Enemy Healing");
        enemyHealth = enemyHealth + 10;
    }
}
