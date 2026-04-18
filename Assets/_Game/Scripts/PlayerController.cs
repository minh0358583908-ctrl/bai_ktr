using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace _Game
{
    public class PlayerController : MonoBehaviour
    {
        public float moveForce = 10f;
        public float jumpForce = 300f;
        private Rigidbody rb;
        private bool isGrounded;
        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }
        void FixedUpdate()
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 direction = new Vector3(h,0 ,v);
            rb.AddForce(direction * moveForce);
            if (Input.GetKey(KeyCode.Space) && isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce);
                isGrounded = false;
            }
        }
    }
}