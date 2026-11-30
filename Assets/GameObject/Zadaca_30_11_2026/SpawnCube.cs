using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnCube : MonoBehaviour
{
    public GameObject cubePrefab;

    public Material green;
    public Material red;

    private GameObject newCube;

    void Start()
    {
        CreateCubes();
    }

    void CreateCubes()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector3 spawnPosition = new Vector3(i * 2, 5, 0);

            newCube = Instantiate(cubePrefab, spawnPosition, Quaternion.identity);

            newCube.GetComponent<MeshRenderer>().material.color =
                new Color(Random.value, Random.value, Random.value);

            newCube.AddComponent<Rigidbody>();

            CubeCollision behavior = newCube.AddComponent<CubeCollision>();

            behavior.green = green;
            behavior.red = red;
        }
    }  
}
