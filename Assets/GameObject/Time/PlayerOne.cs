using System.Timers;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerOne : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float counter;
    public Key left = Key.A;
    public Key right = Key.D;
    public Key forward = Key.W;

    public Key back = Key.S;

    public float timer;

    public float levelTimer = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider collider)
    {
        counter++;
        Destroy(collider.gameObject);
        if (counter == 5)
        {
            Debug.Log("Pobjeda!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[right].isPressed)
        {
            gameObject.transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        }

        if (Keyboard.current[left].isPressed)
        {
            gameObject.transform.position += new Vector3(-moveSpeed *Time.deltaTime, 0, 0);
        }

        if (Keyboard.current[forward].isPressed)
        {
            gameObject.transform.position += new Vector3(0, 0, moveSpeed * Time.deltaTime);
        }

        if (Keyboard.current[back].isPressed)
        {
            gameObject.transform.position += new Vector3(0, 0, -moveSpeed * Time.deltaTime);
        }
        timer+=Time.deltaTime;
        if (timer >= levelTimer && counter < 5)
        {
            Debug.Log("Luzer!");
        }
    }
}
