using UnityEngine;

public class SpawnMeta : MonoBehaviour
{
    public GameObject metaPrefab;
    public int brojMeta = 3;
    public float razmak = 6f;

    void Start()
    {
        for (int i = 0; i < brojMeta; i++)
        {
            Vector3 position = new Vector3(-8 + i * razmak, 1, 12);

            Instantiate(metaPrefab, position, Quaternion.identity);
        }
    }
}
