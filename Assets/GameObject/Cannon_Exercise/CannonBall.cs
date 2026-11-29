using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public float snaga = 2000;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.AddForce(transform.up * snaga);
        
    }

}
