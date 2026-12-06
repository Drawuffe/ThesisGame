using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class CharacterMovement : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    private RectTransform rectTransform;
    public Transform characterParentTransform;
    private Image image;
    public bool characterPlaced = false;
    public Transform originalTransform;
    private AnimalCollision animalCollision;
    private Vector3 grabOffset;
   
    


    //when moving character the green highlighter effect for burrow placement is off
    //when character is not releaased on a burrow piece than snap it back to the parent
    //highlight the pieces that the character can be placed
    //when character is placed, have it be replaced with the new character sprite

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        originalTransform = transform.parent;
        
        
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {   
        GameManager.Instance.characterMoving = true;
        characterParentTransform = transform.parent;
        image.raycastTarget = false;
        rectTransform.SetParent(rectTransform.root);
        rectTransform.SetAsLastSibling();
        grabOffset = rectTransform.position - (Vector3)eventData.position;
        

    }

    public void OnDrag(PointerEventData eventData)
    {

        
        rectTransform.position = (Vector3)eventData.position + grabOffset;

    }
    public void OnEndDrag(PointerEventData eventData)
    {
        GameManager.Instance.characterMoving = false;
        transform.SetParent(characterParentTransform);
        image.raycastTarget = true;
        GameManager.Instance.CheckForCompletion();
        animalCollision = GetComponentInChildren<AnimalCollision>();
        if(animalCollision == null)
        {
            AnimalManager animalMan = GetComponent<AnimalManager>();
            animalMan.ChangeAnimalSprite();
        }
        else
        {
            animalCollision.CheckRequirements();
        }
        
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            transform.SetParent(originalTransform);
            GameManager.Instance.CheckForCompletion();
            //AnimalManager animalMan = GetComponent<AnimalManager>();
            //animalMan.SetSpriteDefault();
            
    
        }
    }

    
}
