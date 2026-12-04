using UnityEngine;

public class Cetvrti : MonoBehaviour
{
    [SerializeField] GameObject prefabKocka;
    void Start()
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject go = Instantiate(prefabKocka);
//GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.localPosition += new Vector3(1.5f * i, 4, 1);
        }
    }
}