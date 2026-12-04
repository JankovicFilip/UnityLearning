using UnityEngine;
using UnityEngine.InputSystem;

public class Treci : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        if(Keyboard.current == null || audioSource == null) return;
        
        if (Keyboard.current[Key.Space].wasPressedThisFrame)
        {
            audioSource.PlayOneShot(audioClip);
        }
    }
}
