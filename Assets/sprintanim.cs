using UnityEngine;

public class SpriteBob : MonoBehaviour
{
    public Animator animator;          
    public float idleAmount = 0.02f;
    public float walkAmount = 0.04f;
    public float sprintAmount = 0.1f;
    public float idleSpeed = 4f;
    public float sprintSpeed = 20f;

    Vector3 start;

    void Start() { start = transform.localPosition; }

    void Update()
    {
        bool moving = animator.GetBool("IsMoving");
        bool sprinting = animator.GetBool("IsSprinting");

        float amount = sprinting ? sprintAmount : moving ? walkAmount : idleAmount;
        float speed = sprinting ? sprintSpeed : idleSpeed * (moving ? 2f : 1f);

        transform.localPosition = start + Vector3.up * Mathf.Sin(Time.time * speed) * amount;
    }
}