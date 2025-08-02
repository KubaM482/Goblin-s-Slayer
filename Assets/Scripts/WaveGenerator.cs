using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using Mono.Cecil;
using JetBrains.Annotations;
[System.Serializable]
public class WaveHandler
{
    public int EnemyNumber;
    public List<EnemyTypeData> enemyTypes;
}
[System.Serializable]
public class EnemyTypeData
{
    public GameObject enemyPrefab;
    public float weight;

 }

[System.Serializable]
public class WaveGenerator : MonoBehaviour
{
    public List<WaveHandler> waves;
    public int enemiesAlive = 0;
    public int currentWaveIndex = 0;

    public void Start()
    {
        StartNextWave();
    }

    public void Update()
    {
        Debug.Log(enemiesAlive);
    }

    public void spawnEnemies(List<EnemyTypeData> enemyTypes, int enemyNumber)
    {
        for (int i = 0; i < enemyNumber; i++)
        {
            GameObject enemyToSpawn = ChooseWeightedRandomEnemy(enemyTypes);
            GameObject spawnedEnemy = Instantiate(enemyToSpawn, transform.position, quaternion.identity);


            enemiesAlive++;


            EnemyBase enemyScript = spawnedEnemy.GetComponent<EnemyBase>();
            if (enemyScript != null)
                enemyScript.waveGenerator = this;
        }
    }

    public GameObject ChooseWeightedRandomEnemy(List<EnemyTypeData> types)
    {
        float totalWeight = 0f;

        foreach (var type in types)
            totalWeight += type.weight;

        float randomvalue = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;


        foreach (var type in types)
        {
            cumulative += type.weight;
            if (randomvalue <= cumulative)
                return type.enemyPrefab;
        }

        return types[0].enemyPrefab;


    }

    public void OnEnemyKilled()
    {
        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            StartNextWave();
        }
    }

    public void StartNextWave()
{
    if (currentWaveIndex >= waves.Count)
    {
        return;
    }

    WaveHandler wave = waves[currentWaveIndex];
    spawnEnemies(wave.enemyTypes, wave.EnemyNumber);

    currentWaveIndex++;
}


}

