using System;
using UnityEngine;

public class BallBounce : MonoBehaviour
{
    [SerializeField] AudioSource hitSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Plane"))
        {
            hitSound.PlayOneShot(hitSound.clip);
            Debug.Log("Hit");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
