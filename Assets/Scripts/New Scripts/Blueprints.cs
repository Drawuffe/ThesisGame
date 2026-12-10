using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Blueprints", menuName = "Scriptable Objects/Blueprints")]
public class Blueprints : ScriptableObject
{

    //Scriptable object for the burrow pipes/holes being placed.
    public Sprite image;
    public string itemName;
    public string itemNameAnimals;
    public bool roomCheck;
    
    //public int cost;
    //public int workersNeeded;
    //public bool collected = false;
    //public bool placed = false;
    public string targetTag = "Untagged";


    

}
