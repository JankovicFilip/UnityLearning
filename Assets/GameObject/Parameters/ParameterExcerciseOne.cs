using UnityEngine;

public class ParameterExcerciseOne : MonoBehaviour
{
    [SerializeField] Vector3 povecanje;
    [SerializeField] Color color = Color.green;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Change>().ChangeScaleAndColor(color, povecanje);
        }
    }
}
   