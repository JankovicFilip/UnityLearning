using System;
using UnityEngine;

public class CubesPrefabBody : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] audioClip;
    Rigidbody rb;
    bool isPaused = false;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Plane"))
        {
            gameObject.GetComponent<MeshRenderer>().material.color = Color.red;
            audioSource.PlayOneShot(audioClip[0]);
            isPaused = false;
        }

        if (Time.timeScale == 0)
        {
            audioSource.PlayOneShot(audioClip[1]);
        }
    }

    public void Paused()
    {
        audioSource.PlayOneShot(audioClip[1]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
