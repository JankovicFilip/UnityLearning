using UnityEngine;

public class Zid : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<KuglaHomework>().PromijeniVelicinu(1f);
        }
    }
}
