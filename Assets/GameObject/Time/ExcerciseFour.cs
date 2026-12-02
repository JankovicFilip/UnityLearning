using System;
using System.Timers;
using UnityEngine;
using Random = UnityEngine.Random;

public class ExcerciseFour : MonoBehaviour
{
    public GameObject cube;

    private float x;
    private float y;
    private float z;
    [SerializeField] private float timer = 1f;
    [SerializeField] private float timeDuration = 1f;
    [SerializeField] private float endCounter;
    

    [SerializeField] private float endTimer = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RandomSpawn();
    }

    public void RandomSpawn()
    {
        float x = Random.Range(-20, 20);
        float y = Random.Range(-20, 20);
        float z = Random.Range(-20, 20);
        timer += Time.deltaTime;

        if (timer >= timeDuration)
        {
            Instantiate(cube, new Vector3(x, y, z), Quaternion.identity);
            cube.tag = "Cube";


            timer = 0;
        }

        endCounter += Time.deltaTime;
        if (endCounter >= endTimer)
        {
            var clones = GameObject.FindGameObjectsWithTag("Cube");
            foreach (var clone in clones)
            {
                Destroy(clone);
            }

            Debug.Log("Kraj!");
        }
    }
}
