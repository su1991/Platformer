using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 3f;
    public int damage = 1;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime); 
    }

    void OnTriggerEnter2D(Collider2D other)
    {


        Debug.Log("Touched: " + other.name + " | tag: " + other.tag + " | root tag: " + other.transform.root.tag);

        bool isEnemy = other.CompareTag("Enemy") || other.transform.root.CompareTag("Enemy");
        bool isWall = other.CompareTag("Wall");
        if (isEnemy)
        {
            EnemyHealth eh = other.GetComponentInParent<EnemyHealth>();
            if (eh == null)
            {
                Debug.LogWarning("Hit " + other.name + " but found NO EnemyHealth script");
            }
            else
            {
                Debug.Log("Hit enemy, health before: " + eh.health);
                eh.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (isWall)
        {
            Destroy(gameObject);
        }
    }

}