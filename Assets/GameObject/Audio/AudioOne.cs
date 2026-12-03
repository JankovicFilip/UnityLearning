using System;
using UnityEngine;

public class AudioOne : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;

    private void Start()
    {
        audioSource.clip = null;   //namjestamo audio clip
        audioSource.PlayOneShot(audioClip); //jednom pustimo audio(najcesce za pucanj i slicno)
        audioSource.Play(); //Sviraj audio
        audioSource.Stop(); //Zaustavi
        audioSource.Pause(); //Pauziraj
        
        if (audioSource.isPlaying) //Je li audio svira
        {
            
        }
        audioSource.loop = true;
    }
}
