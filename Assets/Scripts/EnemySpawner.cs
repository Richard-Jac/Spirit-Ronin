using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public GameObject prefab;
    public int weight = 1;
}

public class EnemySpawner : MonoBehaviour
{
    public List<EnemyData> enemiesToSpawn;
    public Transform mainCharacter;

    public float minWait = 1f;
    public float maxWait = 7f;

    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    private IEnumerator SpawnEnemy()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minWait, maxWait));

            GameObject chosenEnemy = GetRandomEnemyWeighted();
            Vector3 spawnPos = transform.position;
            if (chosenEnemy.GetComponent<DemonEnemy>() != null) spawnPos.y += 1.5f;
            GameObject enemyObj = Instantiate(chosenEnemy, spawnPos, Quaternion.identity);

            BaseEnemy enemy = enemyObj.GetComponent<BaseEnemy>();
            if (enemy != null)
            {
                Health health = mainCharacter.GetComponent<Health>();
                enemy.SetTarget(mainCharacter.position, health);
            }
        }
    }

    GameObject GetRandomEnemyWeighted()
    {
        int totalWeight = 0;
        foreach (var e in enemiesToSpawn)
            totalWeight += e.weight;

        int rand = Random.Range(0, totalWeight);

        int current = 0;
        foreach (var e in enemiesToSpawn)
        {
            current += e.weight;
            if (rand < current)
                return e.prefab;
        }

        return enemiesToSpawn[0].prefab;
    }
}