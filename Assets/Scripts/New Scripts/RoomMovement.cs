using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class RoomMovement : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler, IPointerDownHandler
{
    public RectTransform rectTransform;
    public Transform parentTransform;
    public Transform originalTransform;
    public bool canClick = false;

    public Image image;
    bool isRotating = false;
    float duration = 0.3f;
    private Color originalColor;
    private int selectedIndex;
    private Vector3 grabOffset;


    void Start()
    {
        originalTransform = transform.parent;

        rectTransform = GetComponent<RectTransform>();
        originalColor = image.color;
        

    }

    // Update is called once per frame
    public void OnBeginDrag(PointerEventData eventData)
    {
        GameManager.Instance.pieceButtons.SetActive(false);
        parentTransform = transform.parent;
        image.raycastTarget = false;
        image.color = Color.yellow;

        if(transform.parent.name is "Screen" )
        {
            
            parentTransform = transform.parent;
        }
        else
        {
            rectTransform.SetParent(rectTransform.root);
            rectTransform.SetAsLastSibling();
        }

        grabOffset = rectTransform.position - (Vector3)eventData.position;

        
    }

    public void OnDrag(PointerEventData eventData)
    {

        
        rectTransform.position = (Vector3)eventData.position + grabOffset;
        if (canClick)
        {

            
        

        }
        else
        {
            print("can't click");
        }

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("item dropped");
        transform.SetParent(parentTransform);
        
        image.raycastTarget = true;
        image.color= originalColor;
        GameManager.Instance.audioController.PlayAudio(2);
        GameManager.Instance.CheckForCompletion();
        GameManager.Instance.CheckPipes();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GameManager.Instance.instantiateParent = rectTransform.parent;

    }
 
    public void OnPointerClick(PointerEventData eventData)
    {
        
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            transform.SetParent(originalTransform);
            foreach (Transform child in this.transform)
            {
                if (child.TryGetComponent<TunnelCollision>(out TunnelCollision script))
                {
                    script.SetBoolTrue();
                }
                
            }
            GameManager.Instance.CheckForCompletion();
            GameManager.Instance.CheckPipes();

            
        }
        else
        {
            TriggerRotation();
        }
 
    }

    public void TriggerRotation()
    {

        if (!isRotating)
        {
            StartCoroutine(RotateRoutine(-90f));
            GameManager.Instance.audioController.PlayAudio(3);
            GameManager.Instance.CheckForCompletion();
            
        }
    }

    private IEnumerator RotateRoutine(float angle)
    {
        isRotating = true;

        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0, 0, angle);
        float timePassed = 0f;

        while (timePassed < duration)
        {
            timePassed += Time.deltaTime;
            // Smoothly lerp the rotation over time
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, timePassed / duration);
            yield return null;
        }

        // Ensure it snaps perfectly to the final target angle
        transform.rotation = targetRotation; 
        //GameManager.Instance.CheckForCompletion();
        isRotating = false;
        
    }

    public void ClearBurrowColliders(Transform currentTransform)
    {
        for (int i = currentTransform.childCount - 1; i >= 0; i--)
        {
            GameManager.Instance.allColliders.Remove(currentTransform.GetChild(i).gameObject);
            Destroy(currentTransform.GetChild(i).gameObject);
        }
    }
}
