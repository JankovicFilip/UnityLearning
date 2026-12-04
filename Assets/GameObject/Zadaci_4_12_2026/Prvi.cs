using UnityEngine;
using UnityEngine.InputSystem;

public class Prvi : MonoBehaviour
{
    [SerializeField] GameObject cube;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Instantiate(cube, transform.position, transform.rotation);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.H].wasPressedThisFrame)
        {
            cube.SetActive(false);
        }
        if(Keyboard.current[Key.J].wasPressedThisFrame)
        {
            cube.SetActive(true);
        }
    }
}
