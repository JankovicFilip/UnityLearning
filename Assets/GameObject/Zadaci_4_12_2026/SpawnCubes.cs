using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnCubes : MonoBehaviour
{
    [SerializeField] GameObject cubePrefab;
    Vector3 spawnPosition;
    private float timer = 1.5f;
    private bool isPaused;

    void RandomSpawn()
    {
        spawnPosition = new Vector3(Random.Range(-20f, 20f), 4, Random.Range(-20f, 20f));
        Instantiate(cubePrefab, spawnPosition, Quaternion.identity);
    }
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= 1.5)
        {
            RandomSpawn();
            timer = 0;
        }

        if (Keyboard.current[Key.P].wasPressedThisFrame)
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0 : 1;
            GetComponent<CubesPrefabBody>().Paused();

            
        }
        
    }
}
