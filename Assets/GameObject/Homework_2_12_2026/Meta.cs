using UnityEngine;

public class Meta : MonoBehaviour
{
    public float brzina = 2f;
    public float vrijemeSmjera = 2f;
    int smjer = 1;
    float timer;
    int brojPogodaka;

    void Update()
    {
        transform.position += new Vector3(smjer * brzina * Time.deltaTime, 0, 0);

        timer += Time.deltaTime;
        if (timer >= vrijemeSmjera)
        {
            smjer *= -1;
            timer = 0;
        }
    }

    public void Pogodi(Color boja)
    {
        brojPogodaka++;

        if (brojPogodaka == 1)
        {
            GetComponent<MeshRenderer>().material.color = boja;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
