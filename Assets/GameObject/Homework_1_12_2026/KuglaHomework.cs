using UnityEngine;

public class KuglaHomework : MonoBehaviour
{
    public float pocetnaSnaga = 200;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // malo pocetno guranje da kugla dode do prve zone
        Ubrzaj(pocetnaSnaga);
    }

    public void Ubrzaj(float snaga)
    {
        // Vector3.forward = uvijek naprijed po Z osi
        // (transform.forward se mijenja dok se kugla kotrlja)
        rb.AddForce(Vector3.forward * snaga);
    }

    public void PromijeniVelicinu(float velicina)
    {
        transform.localScale = new Vector3(velicina, velicina, velicina);
    }
}
