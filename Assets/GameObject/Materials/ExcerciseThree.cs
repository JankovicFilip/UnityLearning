using UnityEngine;

public class ExcerciseThree : MonoBehaviour
{
    public GameObject cube;

    public Material crveni;

    public Material plavi;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            float randomY = Random.Range(1f, 10f);
            float randomZ = Random.Range(15f, 35f);
            float randomX = Random.Range(-10f, 10f);

            Vector3 position = new Vector3(
                randomX,
                randomY,
                randomZ
            );
            GameObject newCube = Instantiate(
                cube,
                position,
                Quaternion.Euler(0, 90, 0)
            );
            // ovo stvara boju jenu plavu jednu crveni, naizmjenicno
            if (i % 2 == 0)
            {
                cube.GetComponent<Renderer>().material = crveni;
            }
            else
            {
                cube.GetComponent<Renderer>().material = plavi;

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
