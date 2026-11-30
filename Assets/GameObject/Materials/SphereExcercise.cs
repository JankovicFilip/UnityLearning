using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SphereExcercise : MonoBehaviour
{
    public Color[] color;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        
    }
    
    // dodati rigid body u unity
    // napraviti physx i staviti bounciness i maximum
    
    private Color RandomColor()
    {
        int randomNumber = Random.Range(0, color.Length);
        return color[randomNumber];
    }

    private void OnCollisionEnter(Collision collision)
    {
        GetComponent<MeshRenderer>().material.color = RandomColor();

    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
