using UnityEngine;

public class SpawnObjects : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;

    private GameManager gm;
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = Vector2.left * (speed + gm.speedMultiplier);
    }
}
