using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace _Game
{
    public class Bumper : MonoBehaviour
    {
        public float force = 700f;

        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

                rb.AddForce(Vector3.up * force);
            }
          
        }
    }
}
