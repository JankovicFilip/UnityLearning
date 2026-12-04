using System;
using UnityEngine;

public class CubePrefabSedmi : MonoBehaviour
{
    [SerializeField] private float snaga = 20f;
    [SerializeField] private float iznosSmanjenja = 0.2f;
    private void Start()
    {
        GetComponent<Rigidbody>().AddForce(transform.forward * snaga, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Target")
        {
            other.gameObject.GetComponent<NewMeta>().Smanji(iznosSmanjenja);
            Destroy(this.gameObject);
        }
    }
}
