using System.Collections;
using UnityEngine;

public class StarVFX : MonoBehaviour
{

    public RectTransform starPrefab;
    //public RectTransform canvasRect;
    public RectTransform targetSlot;
    public float duration = 0.75f;
    public float arcHeight = 150f;
    public AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public void SpawnAndFlyStar()
    {
      
        RectTransform star = Instantiate(starPrefab, GameManager.Instance.instantiateParent);
        
        
        star.anchoredPosition = Vector2.zero;
        star.localScale = Vector3.one * 1.5f; 

        StartCoroutine(AnimateStar(star));
    }

    private IEnumerator AnimateStar(RectTransform star)
    {
        Vector2 startPos = star.anchoredPosition;
   
        Vector2 endPos = GameManager.Instance.instantiateParent.InverseTransformPoint(targetSlot.position);

        Vector3 startScale = star.localScale;
        Vector3 endScale = Vector3.one;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curvedT = easeCurve.Evaluate(t);

      
            Vector2 currentPos = Vector2.Lerp(startPos, endPos, curvedT);
            currentPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

            star.anchoredPosition = currentPos;
            star.localScale = Vector3.Lerp(startScale, endScale, curvedT);

            yield return null;
        }

   
        star.anchoredPosition = endPos;
        star.localScale = endScale;

      
        OnStarArrived(star);
    }

    private void OnStarArrived(RectTransform star)
    {
       
        targetSlot.gameObject.SetActive(true);
        Destroy(star.gameObject);
    }
}
