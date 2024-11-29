using Unity.Cinemachine;
using UnityEngine;
using System.Collections.Generic;

public class Switch2D3D : MonoBehaviour
{
    //reference to the main camera
    public Camera CameraMain;
    //reference to the cinemachine 2D camera
    public CinemachineCamera Camera2D;
    //reference to the cinemachine 3D camera
    public CinemachineCamera Camera3D;
    /*boolean that tracks in which dimension we are. 
    The default is true, because every level starts in 2D */
    bool isView2D = true;
    /*list to store the original positions of the gameobjects tagged "Height" 
    when switching from 3D to 2D*/
    private List<Vector3> originalPositions = new List<Vector3>();
    /*list to store the original scales of the gameobjects tagged "Obstacle" 
    when switching from 3D to 2D*/
    private List<Vector3> originalScales = new List<Vector3>();
    /*reference to a gameobject block to which the obstacles move when
    switching from 3D to 2D*/
    public Transform Reference;
    //Reference to the player object
    public GameObject Player;
    //reference to the object hit by the Physics.raycast function
    public RaycastHit RaycastHitObject;
    //reference to the ground layer
    public LayerMask groundLayer;
    
    /*Idea: 
    when switching from 3D to 2D, stretch the objects so that the player cannot move in front or 
    behind the obstacles in 2D
    Problems:
    - when stretching (changing the scale) of an objects, it scales from both sides,
    so sometimes the player can still move in front or behind an obstacle in 2D
    - if it scales from both sides the objects exceeds the camera so it becomes invisible
    I don't know to fix that*/
    
    // Initialisaion
    void Start()
    {
        //Array of the obstacles
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            //store original position and scale 
            originalPositions.Add(obstacle.transform.position);
            originalScales.Add(obstacle.transform.localScale);
            
            Vector3 pos = obstacle.transform.position;
            Vector3 scale = obstacle.transform.localScale;
            //move obstacles to the reference block (in this case the front of the level)
            obstacle.transform.position = new Vector3(pos.x, pos.y, Reference.transform.position.z);
            //stretch objects in one direction only so that it doesn't exceed the camera
            obstacle.transform.localScale = new Vector3(scale.x, scale.y, 20f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        //switch dimensions using e
        if (Input.GetKeyDown(KeyCode.E))
        {
            //check if we are in 2D
            if (isView2D)
            {
                //switch camreras
                Camera2D.Priority = 0;
                Camera3D.Priority = 1;
                CameraMain.orthographic = false;
                
                //array of obstacles 
                GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
                for(int i = 0; i < obstacles.Length; i++)
                {
                    /*physics.raycast casts a ray from an object (in this the player) and gives info the object it hits
                    if the player is on a platform in 2D and we switch to 3D, we want the player to stay on the platform
                    and not fall off. the following if statement does just that*/
                    
                    //returns true if player stands on an object
                    if(Physics.Raycast(Player.transform.position, new Vector3(0, -1, 0), out RaycastHitObject, 1f))
                    {
                        /*Get the parent the object that is hit because i constructed the objects in a weird way
                        in the hierarchy window in the unity editor*/
                        GameObject hitParent;
                        
                        if (RaycastHitObject.collider.transform.parent != null)
                        {
                            hitParent = RaycastHitObject.transform.parent.gameObject;
                        }
                        else
                        {
                            //if the object that is hit has no parent, return the object itself
                            hitParent = RaycastHitObject.collider.gameObject;
                        }
                        
                        //sanity check: should show "height" when standing on obstacle    
                        Debug.Log("Raycast hit: " + hitParent.name);
                        /*if the parent is an "obstacle" teleport the player to the original position of
                        the obstacles*/
                        if(hitParent == obstacles[i])
                        {
                            CharacterController cc = Player.GetComponent<CharacterController>();
                            //disable the character controller component otherwise the teleport doesn't work apparently
                            cc.enabled = false;
                            Vector3 playerpos = Player.transform.position;
                            Player.transform.position = new Vector3(playerpos.x, playerpos.y, originalPositions[i].z);
                            //enable charactercontroller again
                            cc.enabled = true;
                        }
                    }
                    //move obstacles tto their original positions
                    obstacles[i].transform.position = originalPositions[i];
                    obstacles[i].transform.localScale = originalScales[i];
                }
            }
            else
            {
                //switch cameras
                Camera2D.Priority = 1;
                Camera3D.Priority = 0;
                CameraMain.orthographic = true;
                
                //array of obstacles
                GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
                foreach(GameObject obstacle in obstacles)
                {
                    //same as in start function
                    Vector3 pos = obstacle.transform.position;
                    Vector3 scale = obstacle.transform.localScale;
                    obstacle.transform.position = new Vector3(pos.x, pos.y, Reference.transform.position.z);
                    obstacle.transform.localScale = new Vector3(scale.x, scale.y, 20f);
                }
            }
            //when we switch dimensions, the boolean should be inverted
            isView2D = !isView2D;
        }
    }
}
