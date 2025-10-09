using UnityEngine;

public class CloudSpawn : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnObject; 
    [SerializeField] private GameObject[] spawnPoints;
    public float timer;
    public float timeBetweenSpawns = 2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > timeBetweenSpawns)
        {
            timer = 0;
            int randN = Random.Range(0, spawnPoints.Length);
            int randObj = Random.Range(0, spawnObject.Length);
            Instantiate(spawnObject[randObj], spawnPoints[randN].transform.position, Quaternion.identity);
        }
        
    }
}
