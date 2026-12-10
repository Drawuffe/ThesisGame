using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SlidingMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public RectTransform menuPanel;

    public Vector2 hiddenPosition = new Vector2(-250f, 0f);
 
    public Vector2 visiblePosition = new Vector2(0f, 0f);

    public float slideDuration = 0.25f;

    private Coroutine slideCoroutine;

    private void Start()
    {
        if (menuPanel != null)
        {
            menuPanel.anchoredPosition = hiddenPosition;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartSlide(visiblePosition);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartSlide(hiddenPosition);
    }

    private void StartSlide(Vector2 targetPosition)
    {
        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
        }
        slideCoroutine = StartCoroutine(SlideRoutine(targetPosition));
    }

    private IEnumerator SlideRoutine(Vector2 targetPosition)
    {
        Vector2 startPosition = menuPanel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / slideDuration);
            
            // SmoothStep creates a nice ease-in, ease-out feel
            t = Mathf.SmoothStep(0f, 1f, t);
            
            menuPanel.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        menuPanel.anchoredPosition = targetPosition;
    }
}
