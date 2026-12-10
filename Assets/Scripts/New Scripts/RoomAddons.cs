using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class RoomAddons : MonoBehaviour
{
    public string roomNameAnimals;
    public string roomName;
    private Sprite roomSprite;
    //public Blueprints[] blueprints;
    private GameObject roomCurrentInstance;
    public GameObject roomPrefab;
    public Transform instantiateParent;
    public Blueprints[] rooms;

    public void SpawnRooms()
    {
        
        if (rooms == null || rooms.Length == 0)
        {
            Debug.Log("No rooms to spawn");
        }
        else
        {
            for (int i = rooms.Length - 1; i >= 0; i--) 
            {
                Blueprints selectedRoom = rooms[i];
                roomCurrentInstance = Instantiate(roomPrefab, instantiateParent, false);      
                roomNameAnimals = selectedRoom.itemNameAnimals;
                roomName = selectedRoom.itemName;
                roomSprite = selectedRoom.image;
                Image image = roomCurrentInstance.GetComponent<Image>();
                image.sprite = roomSprite;
                roomCurrentInstance.tag = selectedRoom.targetTag;
                RoomInstantiated();
                
            }
        }
        

    }

    public void RoomInstantiated()
    {
        
        if(roomName == "Corner")
        {
            Transform childTransform = roomCurrentInstance.transform.GetChild(1); 
            Destroy(childTransform.gameObject);
            
            childTransform = roomCurrentInstance.transform.GetChild(2);
            Destroy(childTransform.gameObject);
            
        }
        if(roomName == "Straight")
        {
            Transform childTransform = roomCurrentInstance.transform.GetChild(0); 
            Destroy(childTransform.gameObject);
            childTransform= roomCurrentInstance.transform.GetChild(2);
            Destroy(childTransform.gameObject);
            
        }
        if(roomName == "Three")
        {
            Transform childTransform = roomCurrentInstance.transform.GetChild(0); 
            Destroy(childTransform.gameObject);
            
        }

        if (roomCurrentInstance != null)
        {
            foreach (Transform childTransform in roomCurrentInstance.transform)
            {
                if (childTransform.TryGetComponent<TunnelCollision>(out TunnelCollision script))
                {
                    GameManager.Instance.homeColliders.Add(childTransform.gameObject);
                    GameManager.Instance.burrowColliders.Add(childTransform.gameObject);
                    script.SetBoolTrue();
                }
                
            }
        }

        GameManager.Instance.roomList.Add(roomCurrentInstance);
        StoredRoomInfo roomInfo = roomCurrentInstance.GetComponent<StoredRoomInfo>();
        roomInfo.StoreInfo(roomName, roomSprite, roomNameAnimals);
        roomInfo.AssignColliders(GameManager.Instance.burrowColliders);
        GameManager.Instance.allColliders.AddRange(GameManager.Instance.homeColliders);
        GameManager.Instance.CleanList(GameManager.Instance.allColliders);
        GameManager.Instance.CleanList(GameManager.Instance.homeColliders);
        GameManager.Instance.audioController.PlayAudio(1);
        GameManager.Instance.CheckForCompletion();


    }
}
