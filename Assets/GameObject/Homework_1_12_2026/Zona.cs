using UnityEngine;

public class Zona : MonoBehaviour
{
    public float snaga;
    public float velicina;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            KuglaHomework kugla = other.GetComponent<KuglaHomework>();
            kugla.Ubrzaj(snaga);
            kugla.PromijeniVelicinu(velicina);
        }
    }
}
