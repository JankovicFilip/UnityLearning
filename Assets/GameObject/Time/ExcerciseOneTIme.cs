using System.Diagnostics.Metrics;
using UnityEngine;

public class ExcerciseOneTIme : MonoBehaviour
{
    [SerializeField] private float timer = 1f;
    [SerializeField] private float timeDuration = 3f;
    [SerializeField] private Color boje;
    void Update()
    {   
        timer += Time.deltaTime;
        if (timer >= timeDuration)
        {
            GetComponent<MeshRenderer>().material.color = new Color(Random.value, Random.value, Random.value);
            timer = 0;
        }
    }
}
