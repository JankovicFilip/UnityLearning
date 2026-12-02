using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class TimeOne : MonoBehaviour
{
    [SerializeField] GameObject prefabKocke;
    [SerializeField] private float timer = 2f;

    [SerializeField] private float timeDuration = 2f;
    private int counter;
    
    void Update()
    {
       timer += Time.deltaTime;
       if (timer >= timeDuration)
       {
           Instantiate(prefabKocke, new Vector3(counter,counter,counter), Quaternion.identity);
           counter++;
           timer = 0;
       }

       if (Keyboard.current[Key.D].wasPressedThisFrame)
       {
           Time.timeScale += 1;
       }
       if (Keyboard.current[Key.A].wasPressedThisFrame)
       {
           Time.timeScale -= 1;
       }
    }
}
