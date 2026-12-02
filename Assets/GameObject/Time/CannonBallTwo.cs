using System;
using UnityEngine;

public class CannonBallTwo : MonoBehaviour
{
    public float snaga = 2000;
    Rigidbody rb;
    private bool isHit;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        rb.AddForce(transform.up * snaga);
    }

    private void Update()
    {
        if (isHit)
        {
            gameObject.transform.localScale -= new Vector3(0.5f, 0.5f, 0.5f) * Time.deltaTime;
            if(transform.localScale.x <= 0 && transform.localScale.y <= 0 &&transform.localScale.z <= 0)
                {
                    Destroy(gameObject);
                }
        }
    }

    void DestroyBall()
    {//ovdje dodati da se postepeno smanjuje
        Destroy(gameObject);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        isHit = true;
    }
}
