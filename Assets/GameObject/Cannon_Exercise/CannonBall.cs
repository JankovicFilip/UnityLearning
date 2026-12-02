using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public float snaga = 2000;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.AddForce(transform.up * snaga * Time.deltaTime);

        Invoke("DestroyBall", 2f);
    }

    void DestroyBall()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            Destroy(collision.gameObject);

            // Cancel destruction if target is hit
            CancelInvoke("DestroyBall");
        }
    }

}
