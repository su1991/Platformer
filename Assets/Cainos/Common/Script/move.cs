using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class move : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;

    [Header("Ground check")]
    public Transform groundCheck;
    public float groundRadius = 0.15f;
    public LayerMask groundLayer;

    Camera cam;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    float x;
    bool isGrounded;

    void Start()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        x = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // flip the sprite to face the movement direction
        if (x > 0) sr.flipX = false;
        else if (x < 0) sr.flipX = true;

        // feed the Animator
        anim.SetFloat("speed", Mathf.Abs(x));
        anim.SetBool("isgrounded", isGrounded);
        anim.SetFloat("Yvelocity", rb.linearVelocity.y);

        Debug.Log("Grounded: " + isGrounded);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);
    }

    void LateUpdate()
    {
        cam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }

    // call this when the player gets hurt (trap, enemy, etc.)
    public void TakeHit()
    {
        anim.SetTrigger("Hit");
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}