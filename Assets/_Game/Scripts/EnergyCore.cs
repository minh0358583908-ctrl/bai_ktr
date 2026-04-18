using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace _Game
{
    public class EnergyCore : MonoBehaviour
    {
        private static int count = 0;

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                count++;
                Debug.Log("da thu thap nang luong! " + count);
                Destroy(gameObject);
            }
        }
    }
}