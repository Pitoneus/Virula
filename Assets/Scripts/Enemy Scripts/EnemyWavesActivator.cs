using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyWavesActivator : MonoBehaviour
{
    [Serializable]
    public class Wave
    {
        public GameObject[] enemies;
        public Transform[] spawnPoints;
        public float spawnInterval = 1f;
        public float waveDelay = 0f;
    }

    public Wave[] waves;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            yield return new WaitForSeconds(waves[i].waveDelay);

            for (int j = 0; j < waves[i].enemies.Length; j++)
            {
                yield return new WaitForSeconds(waves[i].spawnInterval);

                waves[i].enemies[j].transform.position = waves[i].spawnPoints[UnityEngine.Random.Range(0, waves[i].spawnPoints.Length)].position;
                waves[i].enemies[j].SetActive(true);
            }
        }
    }
}
