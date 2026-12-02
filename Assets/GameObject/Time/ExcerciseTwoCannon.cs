using UnityEngine;
using UnityEngine.InputSystem;

public class ExcerciseTwoCannon : MonoBehaviour
{
    public GameObject kugla;
    public Transform shootPoint;
    public Key pause = Key.P;
    private bool isPaused = true;
    [SerializeField] private float timer = 1f;

    [SerializeField] private float timeDuration = 2f;
    void Start()
    {
        
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timeDuration)
        {
            Instantiate(kugla, shootPoint.position, shootPoint.rotation);
            timer = 0;
        }
        if (Keyboard.current[pause].wasPressedThisFrame)
        {
            if(Time.timeScale != 0)
                Time.timeScale = 0;
            //else if{Time.timeScale = 0}
              //  Time.timeScale = 1;
        }
        
    }

    public void Shoot()
    {
        Instantiate(kugla, shootPoint.position, shootPoint.rotation);
    }
}
