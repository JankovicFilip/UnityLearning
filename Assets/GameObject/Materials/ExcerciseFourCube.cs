using System;
using UnityEngine;

public class ExcerciseFourCube : MonoBehaviour
{
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        GetComponent<MeshRenderer>().material =other.gameObject.GetComponent<MeshRenderer>().material;
    }
}
