using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int pointValue = 0;
    [SerializeField] private AudioClip collectSound;

    // Event that other scripts (like a ScoreManager or UI) can listen to
    public static event Action<int> OnCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        
        OnCollected?.Invoke(pointValue);

       
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

       
        Destroy(gameObject);


        Debug.Log( "the score is : " );
        Debug.Log(pointValue);
    }
}
