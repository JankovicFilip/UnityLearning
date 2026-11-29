using UnityEngine;

public class Target : MonoBehaviour
{
    public GameObject target;

    void Start()
    {
        
        for (int i = 0; i < 7; i++)
        {
            float randomY = Random.Range(1f, 10f);
            float randomZ = Random.Range(15f, 35f);
            float randomX = Random.Range(-10f, 10f);

            Vector3 position = new Vector3(
                randomX,
                randomY,
                randomZ
            );

            GameObject newTarget = Instantiate(
                target,
                position,
                Quaternion.Euler(0, 90, 0)
            );

            newTarget.transform.localScale = new Vector3(0, 2, 2);
        }
        
    
    }
}
