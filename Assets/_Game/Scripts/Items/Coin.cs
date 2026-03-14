using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public event Action<Coin> OnCollected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnCollected?.Invoke(this);
        }
    }
}
