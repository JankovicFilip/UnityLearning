using UnityEngine;

public class KuglaZadaca : MonoBehaviour
{
    public float snaga = 40;
    public Color boja = Color.red;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        GetComponent<MeshRenderer>().material.color = boja;

        rb.AddForce(transform.forward * snaga, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Meta meta = collision.gameObject.GetComponent<Meta>();

        if (meta != null)
        {
            meta.Pogodi(boja);
            Destroy(gameObject);
        }
    }
}
