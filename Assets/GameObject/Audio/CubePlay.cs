using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CubePlay : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] private float counter;
    [SerializeField] AudioClip[] clips;
    private float delay = 5f;
    public bool playing;
    private bool hasMusicDied;
    void Start()
    {
        audioSource.clip = clips[0];
        audioSource.Play();
        
    }

    void PlayMusicOne()
    {
        playing = !playing;
        if (playing)
        {
            audioSource.Stop();
            audioSource.clip = clips[1];
            audioSource.Play();
            Debug.Log("prvi");
        }
        if (!playing)
        {
            audioSource.Stop();
            audioSource.clip = clips[0];
            audioSource.Play();
            Debug.Log("drugi");
        }
    }
    void Update()
    {
        counter += Time.deltaTime;
        if (counter >= delay && hasMusicDied)
        {
            PlayMusicOne();
            counter = 0;

        }

        if (Keyboard.current[Key.S].wasPressedThisFrame)
        {
            hasMusicDied = true;
            audioSource.Stop();
        }
    }
}
