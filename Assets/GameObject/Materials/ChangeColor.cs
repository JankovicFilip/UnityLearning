using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeColor : MonoBehaviour
{
    public Material material;
    public Color[] color;
    public Key random = Key.R;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //material = GetComponent<MeshRenderer>().material;
        material.color = RandomColor();
        
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[random].wasPressedThisFrame)
        {
            material.color = RandomColor();
        }
        
    }

    private Color RandomColor()
    {
        int randomNumber = Random.Range(0, color.Length);
        return color[randomNumber];
    }
}
