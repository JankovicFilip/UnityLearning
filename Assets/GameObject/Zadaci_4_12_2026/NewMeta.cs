using UnityEngine;

public class NewMeta : MonoBehaviour
{
    [SerializeField] AudioClip audioClip;
    [SerializeField] private float minSize = 0.3f;
    public void Smanji(float iznos)
    {
        transform.localScale -= Vector3.one * iznos;
        if (transform.localScale.x < minSize)
        {
            AudioSource.PlayClipAtPoint(audioClip,transform.position);
            Destroy(gameObject);
        }
    }
}
