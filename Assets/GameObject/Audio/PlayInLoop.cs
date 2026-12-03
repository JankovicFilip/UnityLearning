using UnityEngine;
public class PlayInLoop : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip audioClip;
    private float musicVolume = 3f;
    void Start()
    {
        audioSource.loop = true;
        audioSource.volume = 0;
        audioSource.clip = audioClip;
        audioSource.Play();
    } 
    void Update()
    {
        if (audioSource.volume < 1)
        {
            audioSource.volume += Time.deltaTime / musicVolume;
        }
    }
}