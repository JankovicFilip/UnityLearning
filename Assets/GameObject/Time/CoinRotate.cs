using UnityEngine;

public class CoinRotate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        transform.Rotate(0,Random.Range(20,180) * Time.deltaTime,0);
    }
}
