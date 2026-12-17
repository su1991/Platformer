using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int health = 3;

    public void TakeDamage(int amount)
    {

        health -= amount;
        if (health <= 0) Die();
        
    }

    void Die()
    {
        Debug.Log("Player died");
        Destroy(gameObject);

        for (int i = 0; i < 4; i++)
        {



        }


        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

   
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.transform.root.CompareTag("Enemy"))
            TakeDamage(1); 
    }

    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.transform.root.CompareTag("Enemy"))
            TakeDamage(1);
    }


}