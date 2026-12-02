using UnityEngine;

public class ZonaBrisanja : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<KuglaZadaca>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}
