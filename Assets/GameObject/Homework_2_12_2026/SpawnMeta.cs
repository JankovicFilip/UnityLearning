using UnityEngine;

public class SpawnMeta : MonoBehaviour
{
    public GameObject metaPrefab;
    public int brojMeta = 3;
    public float razmak = 6f;
    public string[] zastave = { "USA", "Izrael", "Iran" };

    void Start()
    {
        for (int i = 0; i < brojMeta; i++)
        {
            Vector3 position = new Vector3(-8 + i * razmak, 1, 12);

            GameObject novaMeta = Instantiate(metaPrefab, position, Quaternion.identity);

            novaMeta.transform.localScale = new Vector3(3, 2, 0.3f);

            Texture2D zastava = Resources.Load<Texture2D>("Zastave/" + zastave[i % zastave.Length]);
            Material materijal = novaMeta.GetComponent<MeshRenderer>().material;
            materijal.mainTexture = zastava;
            materijal.mainTextureScale = new Vector2(-1, -1);
            materijal.mainTextureOffset = new Vector2(1, 1);
        }
    }
}
