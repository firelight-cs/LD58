using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class ButterflyNet : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D netCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("Name of a trigger parameter in the Animator that starts the net animation.")]
    [SerializeField] private string animationTrigger = "ButterFlyNetAnim";
    [Tooltip("Animator state name for the net animation (used with Play to force restart).")]
    [SerializeField] private string animationStateName = "ButterFlyNetAnim";
    [Tooltip("How long the collider stays active after pressing E (seconds).")]
    [SerializeField] private float activeDuration = 0.25f;

    private Coroutine currentRoutine;

    [Header("Butterfly Collection Tracking (for future use)")]

    public static int yellowButterfliesToCollect { get; private set; } = 4;
    public static int redButterfliesToCollect { get; private set; } = 3;
    public static int greenButterfliesToCollect { get; private set; } = 3;
    public static int purpleButterfliesToCollect { get; private set; } = 4;
    public static int blueButterfliesToCollect { get; private set; } = 3;
    public static int pinkButterfliesToCollect { get; private set; } = 2;
    
    public static event Action OnCountsChanged;
    public static event Action OnButterfliesLevelCollected;
    public static event Action OnMysteriousItemCollected;
    public static int collectedYellowButterflies { get; private set; } = 0;
    public static int collectedRedButterflies { get; private set; } = 0;
    public static int collectedGreenButterflies { get; private set; } = 0;
    public static int collectedPurpleButterflies { get; private set; } = 0;
    public static int collectedBlueButterflies { get; private set; } = 0;
    public static int collectedPinkButterflies { get; private set; } = 0;
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetStaticCountsOnLoad()
    {
        collectedYellowButterflies = collectedRedButterflies = collectedGreenButterflies =
            collectedPurpleButterflies = collectedBlueButterflies = collectedPinkButterflies = 0;
        OnCountsChanged?.Invoke();
    }

    private void Start()
    {
        if (netCollider != null) netCollider.enabled = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (animator != null) animator.enabled = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            AudioManager.Instance.Play("Sack");
            if (currentRoutine != null)
                StopCoroutine(currentRoutine);

            currentRoutine = StartCoroutine(PlayNetOnceRoutine());
        }
    }

    private IEnumerator PlayNetOnceRoutine()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = true;

        if (animator != null)
        {
            animator.enabled = true; // ensure animator runs
            animator.ResetTrigger(animationTrigger);
            animator.SetTrigger(animationTrigger);

            // Force the animation state to start from 0 to avoid repeats/stuck frames.
            // Uses the provided state name; ensure this matches the state in your Animator.
            animator.Play(animationStateName, -1, 0f);
        }

        if (netCollider != null) netCollider.enabled = true;

        yield return new WaitForSeconds(activeDuration);

        if (netCollider != null) netCollider.enabled = false;

        if (animator != null)
        {
            // disable animator so it doesn't influence the sprite after the clip
            animator.ResetTrigger(animationTrigger);
            animator.enabled = false;
        }

        if (spriteRenderer != null) spriteRenderer.enabled = false;

        currentRoutine = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyYellow"))
        {
            collectedYellowButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Yellow butterflies collected: " + collectedYellowButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("EnemyRed"))
        {
            collectedRedButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Red butterflies collected: " + collectedRedButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("EnemyGreen"))
        {
            collectedGreenButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Green butterflies collected: " + collectedGreenButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("EnemyPurple"))
        {
            collectedPurpleButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Purple butterflies collected: " + collectedPurpleButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("EnemyBlue"))
        {
            collectedBlueButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Blue butterflies collected: " + collectedBlueButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("EnemyPink"))
        {
            collectedPinkButterflies++;
            AudioManager.Instance.Play("Pick");
            OnCountsChanged?.Invoke();
            Destroy(collision.gameObject);
            Debug.Log("Pink butterflies collected: " + collectedPinkButterflies);
            return;
        }
        
        if (collision.gameObject.CompareTag("MysteriousObject"))
        {
            OnMysteriousItemCollected?.Invoke();
            AudioManager.Instance.Play("PickMystery");
            Destroy(collision.gameObject);
            Debug.Log("Mysterious item collected!");
            SceneManager.LoadScene(4);
        }

        if (collectedYellowButterflies >= yellowButterfliesToCollect &&
            collectedRedButterflies >= redButterfliesToCollect &&
            collectedGreenButterflies >= greenButterfliesToCollect)
        {
            SceneManager.LoadScene(5);
        }
        
        if (collectedBlueButterflies >= blueButterfliesToCollect &&
            collectedPurpleButterflies >= purpleButterfliesToCollect &&
            collectedPinkButterflies >= pinkButterfliesToCollect)
        {
            OnButterfliesLevelCollected?.Invoke();
            SceneManager.LoadScene(7);
            Debug.Log("All butterflies collected for this level!");
        }
        
    }

    public static void ResetCounts()
    {
        blueButterfliesToCollect = yellowButterfliesToCollect = redButterfliesToCollect = 0;
        OnCountsChanged?.Invoke();
    }
}
