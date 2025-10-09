using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class UIPopWindow : MonoBehaviour
{
    [Header("Animation")]
    public float animationDuration = 0.3f;
    public Ease ease = Ease.OutBack; // nice bounce effect

    private RectTransform rectTransform;
    private Vector3 originalScale;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;

        // start hidden (scale zero & inactive)
        rectTransform.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        rectTransform.DOKill(); // stop ongoing tweens

        // Animate scale from 0 to full size
        rectTransform.localScale = Vector3.zero;
        rectTransform.DOScale(originalScale, animationDuration)
            .SetEase(ease);
    }

    public void Hide()
    {
        rectTransform.DOKill();

        // Animate back to 0 then disable
        rectTransform.DOScale(Vector3.zero, animationDuration)
            .SetEase(Ease.InBack)
            .OnComplete(() => gameObject.SetActive(false));
    }

    public void StartScene()
    {
        SceneManager.LoadScene(3);
    }
}
