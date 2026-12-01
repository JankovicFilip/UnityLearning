using System;
using UnityEngine;

public class Change : MonoBehaviour
{
    private Material materijalNaObjektu;

    private void Start()
    {
        materijalNaObjektu = gameObject.GetComponent<MeshRenderer>().material;
    }

    public void ChangeScaleAndColor(Color color, Vector3 objectScale)
    {
        materijalNaObjektu.color = color;
        transform.localScale = objectScale;
    }
}
