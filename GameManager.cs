using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnObject; 
    [SerializeField] private GameObject[] spawnPoints;
    public float timer;
    public float timeBetweenSpawns;
    
    public float speedMultiplier;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        speedMultiplier += Time.deltaTime * 0.1f;
        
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
