using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallBounce : MonoBehaviour
{
    //[SerializeField] AudioSource hitSound;

    [SerializeField] private AudioSource backgroundMusic;
    bool isMuted;
    void Start()
    {
        PlayBackgroundMusic();
    }
    public void PlayBackgroundMusic()
    {
        backgroundMusic.Play();
        Debug.Log($"Listening to: {backgroundMusic.clip.name}"); 
    }
    /*private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Plane"))
        {
            hitSound.PlayOneShot(hitSound.clip);
            Debug.Log("Hit");
        }
    }*/
    void Update()
    {
        if (Keyboard.current[Key.M].wasPressedThisFrame)
        {
            isMuted = !isMuted;
            backgroundMusic.mute = isMuted;
        }
    }
}