using UnityEngine;

public class Destroy : MonoBehaviour
{
    private Vector3 minScale = new Vector3(0.1f, 0.1f, 0.1f);
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<ChangeScale>().ChangeScaleAndDestroy(new Vector3(0.2f,0.2f,0.2f),false);
            if (collision.gameObject.transform.localScale.x <= minScale.x)
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
