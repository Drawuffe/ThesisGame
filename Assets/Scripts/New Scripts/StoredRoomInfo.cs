using UnityEngine;
using System.Collections.Generic;

public class StoredRoomInfo : MonoBehaviour
{
    public string storedName;
    public string storedNameAnimals_;
    public Sprite storedSprite;
    public int roomIndex;
    public List<GameObject> colliders = new List<GameObject>();
    public void StoreInfo(string roomName, Sprite roomSprite, string roomNameAnimals)
    {
        //roomIndex = index;
        storedName = roomName;
        storedSprite = roomSprite;
        storedNameAnimals_ = roomNameAnimals;
    }

    public void AssignColliders(List<GameObject> colliderList)
    {
        colliders = colliderList;
    }

    
}
