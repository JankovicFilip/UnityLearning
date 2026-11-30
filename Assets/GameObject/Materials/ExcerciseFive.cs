using System;
using UnityEngine;

public class ExcerciseFive : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<MeshRenderer>().material.color ==
            GetComponent<MeshRenderer>().material.color)
        {
            collision.collider.isTrigger = true;
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        other.isTrigger = false;
    }
    
}