using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WolfBehaviour : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float speedIncreasePerRespawn = 1f;

    [Header("Respawn")]
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float minRespawnDelay = 6f;
    [SerializeField] private float maxRespawnDelay = 10f;

    [Header("Collision")]
    [SerializeField] private string playerTag = "Player";

    private void Start()
    {
        if (respawnPoint == null)
            Debug.LogWarning("WolfBehaviour: `respawnPoint` is not assigned.");

        StartCoroutine(RespawnLoop());
    }

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private IEnumerator RespawnLoop()
    {
        while (true)
        {
            float wait = Random.Range(minRespawnDelay, maxRespawnDelay);
            yield return new WaitForSeconds(wait);

            if (respawnPoint != null)
                transform.position = respawnPoint.position;

            speed += speedIncreasePerRespawn;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            AudioManager.Instance.Play("KillPlayer");
            SceneManager.LoadScene(6);
        }
    }
}