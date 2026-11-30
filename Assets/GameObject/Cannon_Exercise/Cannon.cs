using UnityEngine;
using UnityEngine.InputSystem;

public class Cannon : MonoBehaviour
{
    public GameObject kugla;
    public Transform shootPoint;
    public Key shoot = Key.Space;
    public Key right = Key.D;
    public Key left = Key.A;
    public Key up = Key.W;
    public Key down = Key.S;

    public Transform frontwheelleft;
    public Transform frontwheelright;
    public Transform backwheelleft;
    public Transform backwheelright;

    float cannonHeight;
    public float rotationSpeed = 20f;
    
    public Camera mainCamera;
    public float cameraDistance = 8f;
    public float cameraHeight = 3f;
    public float reticleDistance = 20f;
    GameObject reticle;


    void Start()
    {
        shootPoint.localPosition = new Vector3(0, 1, 0);

        transform.rotation = Quaternion.Euler(90, 0, 0);

        CreateWheels();

        cannonHeight = transform.position.y;
        
        CreateReticle();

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
            transform.Rotate(-rotationSpeed * Time.deltaTime, 0, 0, Space.Self);
        }

        if (Keyboard.current[down].isPressed)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0, Space.Self);
        }

        Vector3 angles = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(angles.x, angles.y, 0);

        KeepWheelsGrounded();
        UpdateReticle();
    }
    void CreateWheels()
    {
        frontwheelleft = CreateWheel("frontwheelleft",
            new Vector3(-0.5f, -0.7f, 1f));

        frontwheelright = CreateWheel("frontwheelright",
            new Vector3(0.5f, -0.7f, 1f));

        backwheelleft = CreateWheel("backwheelleft",
            new Vector3(-0.5f, -0.7f, -1f));

        backwheelright = CreateWheel("backwheelright",
            new Vector3(0.5f, -0.7f, -1f));


    }

    Transform CreateWheel(string wheelName, Vector3 position)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        wheel.name = wheelName;
        wheel.transform.SetParent(transform);

        wheel.transform.localPosition = position;
        wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
        wheel.transform.localScale = new Vector3(0.7f, 0.3f, 0.7f);

        return wheel.transform;
    }


    void KeepWheelsGrounded()
    {
        float groundHeight = cannonHeight - 0.7f;

        Vector3 forward = Quaternion.Euler(0, transform.eulerAngles.y, 0) * Vector3.forward;
        Vector3 rightDirection = Quaternion.Euler(0, transform.eulerAngles.y, 0) * Vector3.right;

        Vector3 center = new Vector3(
            transform.position.x,
            groundHeight,
            transform.position.z
        );

        frontwheelleft.position = center + forward + rightDirection * -0.5f;
        frontwheelright.position = center + forward + rightDirection * 0.5f;

        backwheelleft.position = center - forward + rightDirection * -0.5f;
        backwheelright.position = center - forward + rightDirection * 0.5f;

        Quaternion wheelRotation = Quaternion.Euler(0, transform.eulerAngles.y, 90);

        frontwheelleft.rotation = wheelRotation;
        frontwheelright.rotation = wheelRotation;
        backwheelleft.rotation = wheelRotation;
        backwheelright.rotation = wheelRotation;
    }

    void CreateReticle()
    {
        reticle = new GameObject("AimReticle");

        CreateReticlePart(new Vector3(0, 0.3f, 0), new Vector3(0.05f, 0.25f, 0.05f));
        CreateReticlePart(new Vector3(0, -0.3f, 0), new Vector3(0.05f, 0.25f, 0.05f));

        CreateReticlePart(new Vector3(-0.3f, 0, 0), new Vector3(0.25f, 0.05f, 0.05f));
        CreateReticlePart(new Vector3(0.3f, 0, 0), new Vector3(0.25f, 0.05f, 0.05f));
    }

    void CreateReticlePart(Vector3 position, Vector3 scale)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);

        part.transform.SetParent(reticle.transform);

        part.transform.localPosition = position;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = scale;

        Destroy(part.GetComponent<Collider>());
    }
    void UpdateReticle()
    {
        Vector3 direction = shootPoint.up;

        reticle.transform.position = shootPoint.position + direction * reticleDistance;

        reticle.transform.rotation = Quaternion.LookRotation(direction);
    }
    
    void UpdateCamera()
    {
        Vector3 direction = shootPoint.up;

        Vector3 cameraPosition = transform.position
                                 - direction * cameraDistance
                                 + Vector3.up * cameraHeight;

        mainCamera.transform.position = cameraPosition;

        mainCamera.transform.LookAt(reticle.transform.position);
    }
    
    void LateUpdate()
    {
        UpdateCamera();
    }
    
}
