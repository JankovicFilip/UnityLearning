using UnityEngine;

public class Drugi : MonoBehaviour
{
    public GameObject prefabKocka;

    [SerializeField] private float brzinaRotiranja = 45f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //Instantiate(gameObject, prefabKocka.transform.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        prefabKocka.transform.Rotate(new Vector3(0, brzinaRotiranja * Time.deltaTime, 0));

    }
}
