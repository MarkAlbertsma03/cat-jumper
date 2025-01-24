using Unity.Cinemachine;
using UnityEngine;
using System.Collections.Generic;

public class Switch2D3D : MonoBehaviour
{
    public Camera CameraMain;           // reference to main camera
    public CinemachineCamera Camera2D;  // reference to Cinemachine 2D Camera
    public CinemachineCamera Camera3D;  // reference to Cinemachine Freelook Camera

    public GameObject Player;           // reference to player
    private CharacterController cc;     // reference to the CharacterrController
    RaycastHit RaycastHitObject;        // reference to object hit by Physics.raycast()
    public LayerMask groundLayer;       // reference to ground layer
    public bool isView2D = true;        // boolean to check in which perspective we are

    private GameObject[] allobjects;    // array with all GameObjects in the scene
    private List<GameObject> obstacles = new List<GameObject>();     // array of gameobjects tagged 'Obstacle'
    private float StretchFactor = 20f;  // factor that stretches the colliders
    private List<Vector3> originalPositions = new List<Vector3>(); // list to store original position of tagged obstacles
    
    private AudioSource swapSound;
	
    void Awake()
    {
        allobjects = UnityEngine.Object.FindObjectsOfType<GameObject>(); //Some objects may be inactive when pressing play so we have to do this
        foreach (GameObject obj in allobjects)
        {
            if (obj.CompareTag("Obstacle"))
            {
                obstacles.Add(obj);
            }
        } 
        
        foreach (GameObject obstacle in obstacles)
        {
            Vector3 scale = obstacle.transform.localScale;
            obstacle.transform.localScale = new Vector3(scale.x, scale.y, scale.z * StretchFactor);
        }
    }
	
	void Start()
	{
		AudioSource[] sounds = GetComponents<AudioSource>();
		swapSound = sounds[3];
	}

    void Update()
    {
        MovingObject();    
        SwitchPerspective(); 
    }

    void MovingObject()
    {
        //update positions of moving objects
        GameObject[] obst = GameObject.FindGameObjectsWithTag("Obstacle");
        for(int i = 0; i < obst.Length; i++)
        {
            if (obst[i].name == "hitbox")
            {
                originalPositions[i] = obst[i].transform.position; 
            }
        }
    }
    void SwitchPerspective()
    {
         if (Input.GetKeyDown(KeyCode.E))
         {
             swapSound.Play();
             if (isView2D)
             {
                 Camera2D.Priority = 0;
                 Camera3D.Priority = 1;
                 CameraMain.orthographic = false;
                 if(Physics.Raycast(Player.transform.position, new Vector3(0, -1, 0), out RaycastHitObject, 1f)) //is true if player stands on an object
                 {
                     GameObject hitObject = RaycastHitObject.collider.gameObject;    //return object that is hit   
                     Debug.Log("Raycast hit: " + hitObject.name);
                     if(hitObject.CompareTag("Obstacle"))    //if the object is an "Obstacle" teleport the player to their original position in 3D
                     {
                         cc = Player.GetComponent<CharacterController>();
                         cc.enabled = false; //disable the character controller component otherwise the teleport doesn't work apparently
                         Vector3 playerpos = Player.transform.position;
                         Player.transform.position = new Vector3(playerpos.x, playerpos.y, hitObject.transform.parent.position.z);
                         cc.enabled = true;  //enable charactercontroller again
                     }
                 }
                 foreach (GameObject obstacle in obstacles)  //change obstacles to their original scale
                 {
                     Vector3 scale = obstacle.transform.localScale;
                     obstacle.transform.localScale = new Vector3(scale.x, scale.y, scale.z / StretchFactor);
                 }
             }
             else
             {
                 Camera2D.Priority = 1;
                 Camera3D.Priority = 0;
                 CameraMain.orthographic = true;
                 
                 foreach(GameObject obstacle in obstacles)
                 {
                     Vector3 scale = obstacle.transform.localScale;
                     obstacle.transform.localScale = new Vector3(scale.x, scale.y, scale.z * StretchFactor);
                 }
            }
            isView2D = !isView2D; //when we switch dimensions, the boolean should be inverted
        }
    }
}
    
   