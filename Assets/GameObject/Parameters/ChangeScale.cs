using UnityEngine;

public class ChangeScale : MonoBehaviour
{


    public void ChangeScaleAndDestroy(Vector3 objectScale, bool destroy)
    {
        transform.localScale -= objectScale;
        destroy = false;
    }
}
