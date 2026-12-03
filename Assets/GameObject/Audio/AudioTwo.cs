using System.Timers;
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTwo : MonoBehaviour
{
    [SerializeField] AudioClip audioClip;
    [SerializeField] AudioSource audioSource;
    private float counter = 2f;
    private bool shouldVolumeReduce;
    void Start()
    {
        audioSource.volume = 1f;
        audioSource.clip = audioClip;
        audioSource.Play();

    } 
    void Update()
    {
        if (Keyboard.current[Key.S].wasPressedThisFrame) 
        {
            shouldVolumeReduce = true;
        }

        if (shouldVolumeReduce && audioSource.isPlaying)
        {
            audioSource.volume -= Time.deltaTime / counter;
            Debug.Log("play");
            if (audioSource.volume == 0)
            {
                audioSource.Stop();
                Debug.Log("stop");
            }
        }
    }
}
