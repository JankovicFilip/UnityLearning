using UnityEngine;
using UnityEngine.InputSystem;

public class Cannon : MonoBehaviour
{
    public Transform shootPoint;
    public GameObject kugla;
    public Key shoot = Key.Space;
    public Key right = Key.D;
    public Key left = Key.A;
    public Key up = Key.W;
    public Key down = Key.S;

    float rotationSpeed = 90f;

    void Start()
    {
        shootPoint.localPosition = new Vector3(0, 1, 0);
        transform.rotation = Quaternion.Euler(90, 0, 0);
    }

    void Update()
    {
        if (Keyboard.current[shoot].wasPressedThisFrame)
        {
            Instantiate(kugla, shootPoint.position, shootPoint.rotation);
        }

        if (Keyboard.current[right].isPressed)
        {
            transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[left].isPressed)
        {
            transform.Rotate(0, -rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[up].isPressed)
        {
            transform.Rotate(-rotationSpeed * Time.deltaTime, 0, 0, Space.World);
        }

        if (Keyboard.current[down].isPressed)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0, Space.World);
        }
    }
}
