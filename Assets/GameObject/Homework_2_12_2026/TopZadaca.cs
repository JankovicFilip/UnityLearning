using UnityEngine;
using UnityEngine.InputSystem;

public class TopZadaca : MonoBehaviour
{
    public GameObject kugla;
    public Transform shootPoint;
    public Key shoot = Key.Space;
    public Key left = Key.A;
    public Key right = Key.D;
    public float rotationSpeed = 60f;

    public int brojKugli = 6;
    public float vrijemeIgre = 10f;

    float timer;
    bool krajIgre;
    bool pobjeda;
    string poruka = "";
    Texture2D hrvatskaZastava;

    void Start()
    {
        hrvatskaZastava = Resources.Load<Texture2D>("Zastave/Hrvatska");

        Transform tijelo = transform.Find("Tijelo");
        if (tijelo != null)
        {
            Material materijal = tijelo.GetComponent<MeshRenderer>().material;
            materijal.mainTexture = hrvatskaZastava;
            materijal.mainTextureScale = new Vector2(-1, -1);
            materijal.mainTextureOffset = new Vector2(1, 1);
        }
    }

    void Update()
    {
        if (krajIgre)
        {
            return;
        }

        timer += Time.deltaTime;

        if (Keyboard.current[right].isPressed)
        {
            transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[left].isPressed)
        {
            transform.Rotate(0, -rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current[shoot].wasPressedThisFrame && brojKugli > 0)
        {
            Instantiate(kugla, shootPoint.position, transform.rotation);
            brojKugli--;
        }

        ProvjeriKrajIgre();
    }

    void ProvjeriKrajIgre()
    {
        bool imaMeta = FindAnyObjectByType<Meta>() != null;
        bool imaKugli = FindAnyObjectByType<KuglaZadaca>() != null;

        if (!imaMeta)
        {
            pobjeda = true;
            ZavrsiIgru("Hrvatska je pobijedila!");
        }
        else if (timer >= vrijemeIgre)
        {
            ZavrsiIgru("Game Over! Isteklo je vrijeme.");
        }
        else if (brojKugli == 0 && !imaKugli)
        {
            ZavrsiIgru("Game Over! Nema vise kugli.");
        }
    }

    void ZavrsiIgru(string tekst)
    {
        krajIgre = true;
        poruka = tekst;
        Debug.Log(tekst);
        Time.timeScale = 0;
    }

    void OnDestroy()
    {
        Time.timeScale = 1;
    }

    void OnGUI()
    {
        GUIStyle stil = new GUIStyle(GUI.skin.label);
        stil.fontSize = 28;

        float preostaloVrijeme = Mathf.Max(0, vrijemeIgre - timer);
        GUI.Label(new Rect(20, 20, 400, 40), "Kugle: " + brojKugli, stil);
        GUI.Label(new Rect(20, 60, 400, 40), "Vrijeme: " + preostaloVrijeme.ToString("0.0"), stil);

        if (krajIgre)
        {
            GUIStyle velikiStil = new GUIStyle(GUI.skin.label);
            velikiStil.fontSize = 48;
            velikiStil.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, Screen.height / 2 - 120, Screen.width, 100), poruka, velikiStil);

            if (pobjeda)
            {
                float sirina = Screen.width * 0.5f;
                float visina = sirina / 2;
                GUI.DrawTexture(new Rect(Screen.width / 2 - sirina / 2, Screen.height / 2 - 10, sirina, visina), hrvatskaZastava);
            }
        }
    }
}
