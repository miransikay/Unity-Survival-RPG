using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float respawnDelay = 10f;

    private GameObject currentEnemy;

    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy Prefab is not assigned in the EnemySpawner");
            return;
        }

        currentEnemy = Instantiate(enemyPrefab, transform.position, transform.rotation);
        currentEnemy.GetComponent<Animal>().OnDeath += HandleOnEnemyDeath;
    }

    private void OnDestroy()
    { 
        if (currentEnemy != null)
        {
            var animal = currentEnemy.GetComponent<Animal>();
            if (animal != null)
            {
                animal.OnDeath -= HandleOnEnemyDeath; 
            }
        }
    }

    private void HandleOnEnemyDeath()
    {

        currentEnemy = null;
        Invoke(nameof(SpawnEnemy), respawnDelay);
    }


}
