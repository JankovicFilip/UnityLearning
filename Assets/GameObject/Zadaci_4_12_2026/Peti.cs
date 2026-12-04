using UnityEngine;
using UnityEngine.InputSystem;

public class Peti : MonoBehaviour
{
    [SerializeField] Key forward = Key.W;
    [SerializeField] Key backward = Key.S;
    [SerializeField] Key left = Key.A;
    [SerializeField] Key right = Key.D;
    [SerializeField] float speed = 10f;
    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current[forward].isPressed)
        {
            gameObject.transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        if (Keyboard.current[backward].isPressed)
            {
            gameObject.transform.Translate(Vector3.back * speed * Time.deltaTime);
            }
        if (Keyboard.current[left].isPressed)
            {
            gameObject.transform.Translate(Vector3.left * speed * Time.deltaTime);
            }
        if (Keyboard.current[right].isPressed)
            {
            gameObject.transform.Translate(Vector3.right * speed * Time.deltaTime);
            }

        if (gameObject.transform.localPosition.x < -10f || gameObject.transform.localPosition.x > 10f)
        {
            gameObject.transform.localPosition = new Vector3(0,1,0);
        }

        if (gameObject.transform.localPosition.z < -10f || gameObject.transform.localPosition.z > 10f)
        {
            gameObject.transform.localPosition = new Vector3(0,1,0);

        }
    }
}


/* 
 * 
 * Vector3 smjer = Vector3.zero 
 * if(keyboard.current[Key.W].isPressed) smjer += Vector3.forward;    
 * 
 * transform.translate(smjer * brzina * Time.deltaTime * Space.World);
 * 
*/