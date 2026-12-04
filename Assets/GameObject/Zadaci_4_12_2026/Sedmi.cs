using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sedmi : MonoBehaviour
{
    
    [SerializeField] GameObject cubePrefab;
    private void Start()
    {
    }

    private void Update()
    {
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            Instantiate(cubePrefab, transform.position, Quaternion.identity);
        }
    }
}
