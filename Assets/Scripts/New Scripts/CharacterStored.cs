using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CharacterStored : MonoBehaviour, IPointerClickHandler, IBeginDragHandler
{
    public string characterName;
    public string wantInfo_1;
    public string wantInfo_2;
    public string wantInfo_3;
    public string wantInfo_4;
    public string animalRooms, animalRow, animalCol;
    public bool animalAwayFromSmells, animalSmells;
    public Sprite characterSprite;
    public int totalPoints;
    public CharacterText characterText;
    public string animalCollsionName;


    void Start()
    {
        characterText = GameObject.FindGameObjectWithTag("CharacterText").GetComponent<CharacterText>();
    }
    public void StoreValues(string name, string want1, string want2, string want3, string want4, Sprite characterImage, 
    int points, string collisionName, string animalRoomWants, string animalRow_, string animalColumn, 
    bool animalSmell, bool animalSmellPrefs)
    {
        characterName = name;
        wantInfo_1 = want1;
        wantInfo_2 = want2;
        wantInfo_3 = want3;
        wantInfo_4 = want4;
        characterSprite = characterImage;
        totalPoints = points;
        animalCollsionName = collisionName;
        animalRooms = animalRoomWants;
        animalCol = animalColumn;
        animalRow = animalRow_;
        animalSmells = animalSmell;
        animalAwayFromSmells = animalSmellPrefs;
        

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //when an animal is clicked, then it updates the menu with the relavent information.
        characterText.characterImage.sprite = characterSprite;
        //characterText.characterInfo.text = wantInfo_1;
        characterText.characterName.text = characterName;
        if(wantInfo_1 == "")
        {
            if(wantInfo_2 == "")
            {
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want1.text = "No special requests.";
                    }
                    else
                    {
                        characterText.want1.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want1.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
            }
            else
            {
                characterText.want1.text = wantInfo_2;
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want2.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
            }
        }
        else
        {
            characterText.want1.text = wantInfo_1;
            if(wantInfo_2 == "")
            {
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want2.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
            }
            else
            {
                characterText.want2.text = wantInfo_2;
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want3.text = wantInfo_3;
                }
            }
        }
        

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //when an animal is clicked, then it updates the menu with the relavent information.
        characterText.characterImage.sprite = characterSprite;
        //characterText.characterInfo.text = wantInfo_1;
        characterText.characterName.text = characterName;
        if(wantInfo_1 == "")
        {
            if(wantInfo_2 == "")
            {
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want1.text = "No special requests.";
                    }
                    else
                    {
                        characterText.want1.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want1.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
            }
            else
            {
                characterText.want1.text = wantInfo_2;
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want2.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
            }
        }
        else
        {
            characterText.want1.text = wantInfo_1;
            if(wantInfo_2 == "")
            {
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want2.text = "";
                    }
                    else
                    {
                        characterText.want2.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want2.text = wantInfo_3;
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
            }
            else
            {
                characterText.want2.text = wantInfo_2;
                if(wantInfo_3 == "")
                {
                    if(wantInfo_4 == "")
                    {
                        characterText.want3.text = "";
                    }
                    else
                    {
                        characterText.want3.text = wantInfo_4;
                    }
                }
                else
                {
                    characterText.want3.text = wantInfo_3;
                }
            }
        }
        

    }


}
