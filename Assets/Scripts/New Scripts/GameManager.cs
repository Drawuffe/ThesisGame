using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance {  get; private set; }
    [Header("Piece Total for Level")]
    public int cornerPieces = 0;
    public int straightPieces = 0;
    public int threePieces = 0;
    public int fourPieces = 0;
    public TextMeshProUGUI cornerText, straightText, threeText, fourText;
    private int startCornerPieces, startStraightPieces, startThreePieces, startFourPieces;
    public Blueprints[] blueprints;
    public int pieceClicked = 0;
    private string selectedName;
    private Sprite selectedSprite;
    public GameObject burrowPrefab;
    public Transform parentTransform;
    public GameObject newChild;
    private Vector3 worldPosition;
    private GameObject currentInstance;
    public Transform instantiateParent;
    public GameObject pieceButtons;
    public List<GameObject> addedBurrowList = new List<GameObject>();
    public List<GameObject> burrowColliders = new List<GameObject>();
    public List<GameObject> allColliders =  new List<GameObject>();
    public List<GameObject> burrowHoles =  new List<GameObject>();
    public List<GameObject> burrowHomes =  new List<GameObject>();
    public List<GameObject> animalList =  new List<GameObject>();
    public List<GameObject> roomList = new List<GameObject>();
    public List<GameObject> homeColliders = new List<GameObject>();
    //public Image completionImage;
    public GameObject starPrefab;
    public int starCount = 0, lastStarCount = 0;
    public List<GameObject> starContainers = new List<GameObject>();
    public AudioController audioController;
    public bool characterMoving = false;
    public CharacterInfo characterInfo;
    public RoomAddons roomAddons;
    public bool minPipeCorner = true, minPipeStraight=true, minPipeThree=true, minPipeFour=true;
    private StarVFX starEffect;
    private bool animalReqChange = false, pipeMinChange = false, pipeChange = false, animalChange = false;
    private Image childImage;
    public Image slot1, slot2, slot3;
    



    private void Awake()
    {
        if(Instance != null && Instance !=this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    void Start()
    {
        pieceButtons.SetActive(false);

        //completionImage.enabled = false;
        AudioController audioController = GetComponent<AudioController>();
        startCornerPieces = cornerPieces;
        startStraightPieces = straightPieces;
        startThreePieces = threePieces;
        startFourPieces = fourPieces;

        UpdateBurrowButton();
        pieceButtons.SetActive(false);

        BurrowAdd();
        starEffect = GetComponent<StarVFX>();
        characterInfo = GameObject.Find("Characters").GetComponent<CharacterInfo>();
        characterInfo.SpawnAnimals();
        roomAddons = GameObject.Find("RoomContent").GetComponent<RoomAddons>();
        roomAddons.SpawnRooms();
        
        animalChange = CheckAnimalCompletion();
        animalReqChange = AnimalRequirementCheck();
        pipeMinChange = CheckMinPipeCompletion();
        pipeChange = AreAllConditionsMet();
        slot1.enabled = false;
        slot2.enabled = false;
        slot3.enabled = false;
        
    }

    void Update()
    {
        
        if(Input.GetKeyDown(KeyCode.R))
        {
            foreach (GameObject obj in animalList)
            {
                if (obj != null)
                {
                    foreach (Transform child in obj.transform)
                    {
                        AnimalCollision anCol = child.gameObject.GetComponent<AnimalCollision>();
                        anCol.animalCollision = false;
                        anCol.animalRoom = false;
                        anCol.animalColRow = false;
                        anCol.animalSmell = false;
                        
                    }

                    AnimalManager aniMan = obj.GetComponent<AnimalManager>();
                    aniMan.SetSpriteDefault();
                    
                }

            }
            foreach (GameObject obj in addedBurrowList)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }

            
            addedBurrowList.Clear();
            Reset();
        }
        if(AreAllConditionsMet()==true)
        {
            slot1.enabled = true;
            starEffect = slot2.GetComponent<StarVFX>();
            if(starEffect! == null)
            {
                
                starEffect.SpawnAndFlyStar();
            }
        }
        else
        {
            slot1.enabled = false;
        }
        if(CheckAnimalCompletion() == true && AnimalRequirementCheck() == true)
        {
            slot2.enabled = true;
            starEffect = slot2.GetComponent<StarVFX>();
            if(starEffect! == null)
            {
                
                starEffect.SpawnAndFlyStar();
            }
            
        }
        else
        {
            slot2.enabled = false;
        }
        if(CheckMinPipeCompletion() == true)
        {
            slot3.enabled = true;
            starEffect = slot3.GetComponent<StarVFX>();
            if(starEffect! == null)
            {
                
                starEffect.SpawnAndFlyStar();
            };
        }
        else
        {
            slot3.enabled = false;
        }
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("pipes connected: = " + AreAllConditionsMet());
            Debug.Log("animals happy: = " + AnimalRequirementCheck());
            Debug.Log("animals housed: = " + CheckAnimalCompletion());
            Debug.Log("min pipes used: = " + CheckMinPipeCompletion());
        }

        CheckPipes();
        //CheckForCompletion();
    
    }

    public void BurrowPieceFound(int piece)
    {
        //determines what piece the player wants to spawn and finds the piece info in the scriptable object.
        pieceClicked = piece;
        if(piece is 0)
        {

            cornerPieces -= 1;
            cornerText.text = cornerPieces.ToString();
            PieceFound();
   
        }

        if(piece is 1)
        {
            straightPieces -= 1;
            straightText.text = straightPieces.ToString();
            PieceFound();
  
        }
        if(piece is 2)
        {
            threePieces -= 1;
            threeText.text = threePieces.ToString();
            PieceFound();
        }
        if(piece is 3)
        {
            fourPieces -= 1;
            fourText.text = fourPieces.ToString();
            PieceFound();
        }
        

        CheckPipes();
        //CheckForCompletion();

    }

    public void CheckPipes()
    {
        if(cornerPieces >= 0)
        {
            minPipeCorner = true;
            
        }
        if(cornerPieces < 0)
        {
            minPipeCorner = false;
        }
        if(straightPieces >= 0)
        {
            minPipeStraight = true;
            
        }
        if(straightPieces < 0)
        {
            minPipeStraight = false;
        }
        if(threePieces >= 0)
        {
            minPipeThree = true;
            
        }
        if(threePieces < 0)
        {
            minPipeThree = false;
        }
        if(fourPieces >= 0)
        {
            minPipeFour = true;
            
        }
        if(fourPieces < 0)
        {
            minPipeFour = false;
        }
    }

    private void PieceFound()
    {
        //finds the piece in the list of objects
        Blueprints selectedBurrow = blueprints[pieceClicked];
        print(selectedBurrow);

        selectedName = selectedBurrow.name;
        selectedSprite = selectedBurrow.image;
        //add bool to check if its a room or a path
        StartPlacing(selectedName, selectedSprite);
    }


    public void StartPlacing(string burrowName, Sprite burrowImage)
    {
       
        
            
        //instantiates the objects depending on what the index was.
        currentInstance = Instantiate(burrowPrefab,instantiateParent);
        addedBurrowList.Add(currentInstance);
        int index = addedBurrowList.IndexOf(currentInstance);
        Image image = currentInstance.GetComponent<Image>();
        image.sprite = burrowImage;
    
        if(burrowName == "Corner")
        {
            Transform childTransform = currentInstance.transform.GetChild(1); 
            Destroy(childTransform.gameObject);
            
            childTransform = currentInstance.transform.GetChild(2);
            Destroy(childTransform.gameObject);
            
        }
        if(burrowName == "Straight")
        {
            Transform childTransform = currentInstance.transform.GetChild(0); 
            Destroy(childTransform.gameObject);
            childTransform= currentInstance.transform.GetChild(2);
            Destroy(childTransform.gameObject);
            
        }
        if(burrowName == "Three")
        {
            Transform childTransform = currentInstance.transform.GetChild(0); 
            Destroy(childTransform.gameObject);
            
        }
        
        if (currentInstance != null)
        {
            foreach (Transform childTransform in currentInstance.transform)
            {
                burrowColliders.Add(childTransform.gameObject);
            }
        }
        BurrowInfo burrowInfo = currentInstance.GetComponent<BurrowInfo>();
        burrowInfo.AssignColliders(burrowColliders);
        burrowInfo.StoreInfo(burrowName, burrowImage, index);
        pieceButtons.SetActive(false);
        allColliders.AddRange(burrowColliders);
        burrowColliders.Clear();
        CleanList(allColliders);
        audioController.PlayAudio(1);
        //CheckForCompletion();
        //CheckForCompletion();
            
        


    }


    

    public void UpdateBurrowButton()
    {
        //updates the values of the burrow piece menu, showing what pieces are available to the player.
        cornerText.text = cornerPieces.ToString();
        straightText.text = straightPieces.ToString();
        threeText.text = threePieces.ToString();
        fourText.text = fourPieces.ToString();

    }

    public void Reset()
    {
        //resets the game and all its values
        cornerPieces = startCornerPieces;
        straightPieces = startStraightPieces;
        threePieces = startThreePieces;
        fourPieces = startFourPieces;
        UpdateBurrowButton();
        allColliders.Clear();
        BurrowAdd();
        ReparentAnimals();
        ReparentRooms();
        //CheckForCompletion();

        
    }

    public void CleanList(List<GameObject> list)
    {
        //clears out the burrow list.
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] == null)
            {
                list.RemoveAt(i); 
            }
        }

        
    }

    public void CheckForCompletion()
    {
        return;
        //checks for the puzzle completion
        if(AreAllConditionsMet() == true && CheckAnimalCompletion() == true)
        {
            if(pipeChange == false || animalChange == false)
            {
                starCount = starCount + 1;
                StarCheck();
                pipeChange = AreAllConditionsMet();
                animalChange = CheckAnimalCompletion();
            }
            else
            {
                starCount = starCount;
            }
            
            
        }
        else
        {
            
            
        }
        if(AnimalRequirementCheck() == true)
        {
            if(animalReqChange == false)
            {
                starCount = starCount + 1;
                StarCheck();
                animalReqChange = AreAllConditionsMet();
            }
            else
            {
                starCount = starCount;
            }
        }
        else
        {
            
        }
        if(CheckMinPipeCompletion() == true && AreAllConditionsMet() == true && CheckAnimalCompletion() == true)
        {
            if(pipeChange == false || animalChange == false || pipeMinChange == false)
            {
                starCount = starCount + 1;
                StarCheck();
                pipeChange = AreAllConditionsMet();
                animalChange = CheckAnimalCompletion();
                pipeMinChange = CheckMinPipeCompletion();
            }
            else
            {
                starCount = starCount;
            }
        }
        else
        {
            
        }
    }

    public bool CheckAnimalCompletion()
    {

        return burrowHomes.All(obj => obj != null && obj.transform.Find("AnimalPrefab(Clone)") != null);

    }

    public bool CheckMinPipeCompletion()
    {
        if(minPipeCorner == true)
        {
            if(minPipeFour == true)
            {
                if(minPipeStraight == true)
                {
                    if(minPipeThree == true)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
                
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        
        
    }

    public bool AreAllConditionsMet()
    {
        foreach (GameObject go in allColliders)
        {
            if (go == null) continue; 

  
            if (go.TryGetComponent<TunnelCollision>(out var script))
            {
                
                if (!script.colliding)
                {
                    return false; 
                    
                }
            }
            else
            {
                
                continue; 
            }
        }

        return true; 
    }

    public bool AnimalRequirementCheck()
    {
        foreach (GameObject go in animalList)
        {
            if (go == null) continue; 

  
            if (go.TryGetComponent<AnimalManager>(out var script))
            {
                
                if (!script.requirmentsMeet)
                {
                    return false; 
                    
                }
            }
            else
            {
                
                return false; 
            }
        }

        return true; 
    }
    

    private void StarCheck()
    {
        return;
        if (starCount == lastStarCount)
        {
            Debug.Log("nothing to change");
        }
        else
        {
            if (starCount == 0)
            {
                foreach (GameObject obj in starContainers)
                {
                    if (obj == null) continue;

                    childImage = obj.GetComponentInChildren<Image>();
                    if (childImage != null)
                    {
                        childImage.enabled = false;
                    }
                }
                lastStarCount = 0;
                
            }
            if (starCount == 1)
            {
                if (starContainers != null && starContainers.Count > 0)
                {
                    if (starContainers[0] != null && starContainers[0].transform.childCount == 0)
                    {
                        childImage = starContainers[0].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                        
                    }
                }
                for (int i = 1; i < starContainers.Count; i++)
                {
                    if (starContainers[i] != null)
                    {
                        if (childImage != null)
                        {
                            childImage.enabled  = false;
                        }
                        
                    }
                }
                lastStarCount = 1;
            }
            if(starCount == 2)
            {
                if (starContainers != null && starContainers.Count > 0)
                {
                    if (starContainers[0] != null && starContainers[0].transform.childCount == 0)
                    {
                        childImage = starContainers[0].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                    }
                    if (starContainers[1] != null && starContainers[1].transform.childCount == 0)
                    {
                        childImage = starContainers[1].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                    }
                }
                for (int i = 2; i < starContainers.Count; i++)
                {
                    if (starContainers[i] != null)
                    {
                        childImage = starContainers[i].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled  = false;
                            
                        }
                    }
                }
                lastStarCount = 2;
            }
            if(starCount == 3)
            {
                if (starContainers != null && starContainers.Count > 0)
                {
                    if (starContainers[0] != null && starContainers[0].transform.childCount == 0)
                    {
                        childImage = starContainers[0].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                    }
                    if (starContainers[1] != null && starContainers[1].transform.childCount == 0)
                    {
                        childImage = starContainers[1].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                    }
                    if (starContainers[2] != null && starContainers[2].transform.childCount == 0)
                    {
                        childImage = starContainers[2].GetComponentInChildren<Image>();
                        if (childImage != null)
                        {
                            childImage.enabled = true;
                            audioController.PlayAudio(4);
                            starEffect.SpawnAndFlyStar();
                            StartCoroutine(WaitAndDoSomething());
                        }
                    }
                }
                lastStarCount = 3;
            }
        
        }
        
    }


    private void BurrowAdd()
    {
        foreach(GameObject go in burrowHoles)
        {
            allColliders.Add(go);
        }
        foreach(GameObject go in homeColliders)
        {
            allColliders.Add(go);
        }
        //CheckForCompletion();
    }

    private void ReparentAnimals()
    {
        foreach(GameObject obj in animalList)
        {
            CharacterMovement characterMovement = obj.GetComponent<CharacterMovement>();
            characterMovement.transform.SetParent(characterMovement.originalTransform);
                

        }
    }

    private void ReparentRooms()
    {
        foreach(GameObject obj in roomList)
        {
            RoomMovement roomMovement = obj.GetComponent<RoomMovement>();
            obj.transform.SetParent(roomMovement.originalTransform);
   
        }
    }

    IEnumerator WaitAndDoSomething()
    {
        Debug.Log("Action started");

        // Pause execution for 0.25 seconds (note the 'f' for float)
        yield return new WaitForSeconds(0.25f);

        // Code here runs after the 0.25-second delay
        Debug.Log("0.25 seconds have passed!");
    }

    

    
}
