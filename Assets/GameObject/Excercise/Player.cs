using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private int playerMaxHP = 100;
    [SerializeField] private int playerHP;
    [SerializeField] Vector3 position;
    private Vector3 endPosition;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        playerHP = playerMaxHP;
        Debug.Log(playerHP);
    }

    public void PlayerHealth(int amount)
    {
        playerHP -= amount;
        Debug.Log(playerHP);
        if (playerHP <= 0)
        {
            GetComponent<Collider>().isTrigger = true;
        }

    }
}
