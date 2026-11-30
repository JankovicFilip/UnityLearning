using UnityEngine;
using UnityEngine.InputSystem;

public class CubeCollision : MonoBehaviour
{
    public Material green;
    public Material red;

    void Update()
    {
        if (Keyboard.current[Key.R].wasPressedThisFrame)
        {
            GetComponent<MeshRenderer>().material = red;
        }

        if (Keyboard.current[Key.X].wasPressedThisFrame)
        {
            if (GetComponent<MeshRenderer>().material.color == green.color)
            {
                Destroy(gameObject);
            }   
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Plane"))
        {
            GetComponent<MeshRenderer>().material.color = green.color;
        }
    }
}
