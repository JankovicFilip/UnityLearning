using UnityEngine;
using UnityEngine.InputSystem;

public class ExcerciseTwo : MonoBehaviour
{
    public Material[] materijalKojiCeIhMijenjati;

    Material materijalNaModelu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        materijalNaModelu = GetComponent<MeshRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijalKojiCeIhMijenjati[0].color;
        }
        if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijalKojiCeIhMijenjati[1].color;
        }
        if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
        {
            materijalNaModelu.color = materijalKojiCeIhMijenjati[2].color;
        }
        
    }
}
