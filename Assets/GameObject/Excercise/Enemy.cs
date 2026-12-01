using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int enemyDamage;
    
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<Player>().PlayerHealth(enemyDamage);
            other.transform.localPosition -= new Vector3(0.5f, 0, 0);
        }
    }
    
    
    
}
