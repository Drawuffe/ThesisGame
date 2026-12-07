using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;


public class SquirrelInteraction : MonoBehaviour
{
    public Image squirrelImage;
    [SerializeField] private float bounceScale = 1.25f;
    [SerializeField] private float duration = 0.25f;
    private new Vector3 originalScale;
    private Coroutine bounceCoroutine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = squirrelImage.rectTransform.localScale;
    }
    public void SquirrelClicked()
    {
        if (bounceCoroutine != null)
        {
            StopCoroutine(bounceCoroutine);
        }
        bounceCoroutine = StartCoroutine(AnimateBounce());
    }

    private IEnumerator AnimateBounce()
    {
        float halfDuration = duration / 2f;
        float elapsed = 0f;
        Vector3 targetScale = originalScale * bounceScale;

        // 1. Scale up
        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime; 
            float t = elapsed / halfDuration;

            t = Mathf.Sin(t * Mathf.PI * 0.5f); 
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        elapsed = 0f;


        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / halfDuration;
            t = 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
        bounceCoroutine = null;
    }
}
