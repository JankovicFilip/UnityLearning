using UnityEngine;

public class ExerciseOne : MonoBehaviour
{
    private Material metal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        metal = GetComponent<MeshRenderer>().material;
        metal.color = Color.black;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
