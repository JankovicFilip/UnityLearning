using UnityEngine;

public class ExcerciseThreeCube : MonoBehaviour
{
    public Material[] _material;
    public Color[] color;
    private Material _materialTwo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _materialTwo = GetComponent<MeshRenderer>().material;
        _materialTwo.color = randomColor();

        

        
    }

    Color randomColor()
    {
        int randomNumber = Random.Range(0, color.Length);
        return color[randomNumber];
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
