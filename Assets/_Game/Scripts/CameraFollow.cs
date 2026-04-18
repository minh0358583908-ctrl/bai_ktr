using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace _Game
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform player;
        private Vector3 offset;

        void Start()
        {
            offset = transform.position - player.position;
        }

        void LateUpdate()
        {
            transform.position = player.position + offset;
        }
    }
}
