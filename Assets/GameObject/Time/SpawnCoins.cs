using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class SpawnCoins : MonoBehaviour
{
    public GameObject coinPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomSpawn();
    }
    public void RandomSpawn()
    {
        for (int i = 1; i <= 5; i++)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-20,20), 1, Random.Range(-20,20));
            GameObject coin = Instantiate(coinPrefab, randomPosition,Quaternion.identity);
        }
    }
    
}
