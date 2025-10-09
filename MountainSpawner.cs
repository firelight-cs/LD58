using UnityEngine;

public class MountainSpawner : MonoBehaviour
{
    [SerializeField] private GameObject spawnObject; 
    [SerializeField] private GameObject spawnPoint;


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Background"))
        {
            Instantiate(spawnObject, spawnPoint.transform.position, Quaternion.identity);
        }
    }
}
