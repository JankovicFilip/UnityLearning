using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallBounce : MonoBehaviour
{
    //[SerializeField] AudioSource hitSound;

    [SerializeField] private AudioSource backgroundMusic;
    bool isTriggered = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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




    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current[Key.M].wasPressedThisFrame)
        {
            if (isTriggered)
            {
                isTriggered = false;
                backgroundMusic.Stop();
                Debug.Log($"Stopped listening to: {backgroundMusic.clip.name}"); 

                
            }
            else if (isTriggered == false)
            {
                isTriggered = true;
                PlayBackgroundMusic();

            }
        }

    }
}
