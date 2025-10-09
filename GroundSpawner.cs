using System;
using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    [SerializeField] private GameObject spawnObject; 
    [SerializeField] private GameObject spawnPoint;


     void OnTriggerEnter2D(Collider2D collision)
     {
        if (collision.CompareTag("Ground"))
        {
            Instantiate(spawnObject, spawnPoint.transform.position, Quaternion.identity);
        }
    }
}

