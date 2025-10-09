using UnityEngine;

public class MoveClouds : MonoBehaviour
{
    public Vector2 direction = Vector2.right;
    public float speed = 1f;
    private GameManager gm;
        
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 newPosition = (Vector2)transform.position + direction.normalized * (speed+ gm.speedMultiplier) * Time.deltaTime;
        transform.position = new Vector3(newPosition.x, newPosition.y, transform.position.z);
    }
}
