using UnityEngine;

public class FollowShadow : MonoBehaviour
{
    [Header("References")]
    public Transform player;         // Player or parent object
    public float groundY = 0f;       // Y position of the ground
    public float maxHeight = 5f;     // Max player height for smallest shadow
    public float scaleFactor = 0.5f; // How much smaller shadow gets at max height

    private Vector3 originalScale;

    void Start()
    {
        // Remember the starting (correct) shadow size
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (!player) return;

        // 1️⃣ Follow player horizontally (keep same Y)
        transform.position = new Vector3(player.position.x, groundY, transform.position.z);

        // 2️⃣ Compute how far player is above ground
        float height = Mathf.Clamp(player.position.y - groundY, 0f, maxHeight);
        float t = height / maxHeight;

        // 3️⃣ Adjust size *relative* to original scale
        float scaleMultiplier = Mathf.Lerp(1f, scaleFactor, t);
        transform.localScale = originalScale * scaleMultiplier;
    }
}
