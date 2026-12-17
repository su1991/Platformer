using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{

   

    public class TopDownCharacterController : MonoBehaviour
    {
        public float speed;


        public float health;

        private Animator animator;

        Camera cam;

        private void Start()
        {


            animator = GetComponent<Animator>();

            cam = Camera.main;
        }


        private void Update()
        {



            Vector2 dir = Vector2.zero;
            if (Input.GetKey(KeyCode.A))
            {
                dir.x = -1;
                animator.SetInteger("Direction", 3);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                dir.x = 1;
                animator.SetInteger("Direction", 2);
            }

            if (Input.GetKey(KeyCode.W))
            {
                dir.y = 1;
                animator.SetInteger("Direction", 1);
            }
            else if (Input.GetKey(KeyCode.S))
            {
                dir.y = -1;
                animator.SetInteger("Direction", 0);
            }


            dir.Normalize();
            animator.SetBool("IsMoving", dir.magnitude > 0);

            if (!Input.GetKey(KeyCode.LeftShift))
            {
                GetComponent<Rigidbody2D>().linearVelocity = speed * dir;

            }

            else
            {
                GetComponent<Rigidbody2D>().linearVelocity = 3*speed * dir;
            }


        }


        public void LateUpdate()
        {
            cam.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
        }
    }
}
