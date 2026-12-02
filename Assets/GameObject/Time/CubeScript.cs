using System;
using UnityEngine;

public class CubeScript : MonoBehaviour
{
    Rigidbody rb;
    public Color[] colors;
    public bool isColliding = true;
    public float counter;
    public float counterEnd = 3;
    public float turnedGreen;
    public float destroyGreen = 3;
    private bool hasFallen;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void OnCollisionEnter(Collision change)
    {
        if (isColliding)
        {
            GetComponent<MeshRenderer>().material.color = Color.green;
            hasFallen = true;
            
        }
    }
    void Update()
    {
        if (hasFallen == true)
        {
            turnedGreen += Time.deltaTime;
            if (turnedGreen > destroyGreen)
            {

                Destroy(gameObject);
                turnedGreen = 0;

            }
        }
    }
}
