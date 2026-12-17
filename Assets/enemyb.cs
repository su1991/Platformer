using UnityEngine;

public class enemyb : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 5f;

   
   
    
    void Start()
    {
        
    }

  
    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        
       
        
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        
    }
}

