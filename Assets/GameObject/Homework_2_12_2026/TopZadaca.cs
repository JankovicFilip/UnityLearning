using UnityEngine;
using UnityEngine.InputSystem;

public class TopZadaca : MonoBehaviour
{
    public GameObject kugla;
    public Transform shootPoint;
    public Key shoot = Key.Space;
    public Key left = Key.A;
    public Key right = Key.D;
    public float rotationSpeed = 60f;

    void Update()
    {
        if (Keyboard.current[right].isPressed)
        {
            transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[left].isPressed)
        {
            transform.Rotate(0, -rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[shoot].wasPressedThisFrame)
        {
            Instantiate(kugla, shootPoint.position, transform.rotation);
        }
    }
}
