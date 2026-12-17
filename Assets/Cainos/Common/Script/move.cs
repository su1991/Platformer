using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class move : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;


    public string gameSceneName = "mainmenu";
    public GameObject menuPanel;
    public GameObject settingsPanel;   // optional, can stay empty for now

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
        if (Input.GetKeyDown(KeyCode.F))
        {
            anim.SetTrigger("Hit");
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.y, jumpForce);
        }

       
        if (x > 0) sr.flipX = false;
        else if (x < 0) sr.flipX = true;

       
        anim.SetFloat("speed", Mathf.Abs(x));
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("YVelocity", rb.linearVelocity.y);

        Debug.Log("Grounded: " + isGrounded);


        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);
    }

    void LateUpdate()
    {
        cam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }

   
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