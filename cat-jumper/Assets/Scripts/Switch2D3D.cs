using Unity.Cinemachine;
using UnityEngine;
using System.Collections.Generic;

public class Switch2D3D : MonoBehaviour
{
    public Camera CameraMain;
    public CinemachineCamera Camera2D;
    public CinemachineCamera Camera3D;
    bool isView2D = true;
    private List<Vector3> originalPositions = new List<Vector3>();
    private List<Vector3> originalScales = new List<Vector3>();
    public Transform Reference;
    public GameObject Player;
    public RaycastHit RaycastHitObject;
    public LayerMask groundLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            originalPositions.Add(obstacle.transform.position);
            originalScales.Add(obstacle.transform.localScale);
            
            Vector3 pos = obstacle.transform.position;
            Vector3 scale = obstacle.transform.localScale;
            obstacle.transform.position = new Vector3(pos.x, pos.y, Reference.transform.position.z);
            obstacle.transform.localScale = new Vector3(scale.x, scale.y, 20f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isView2D)
            {
                Camera2D.Priority = 0;
                Camera3D.Priority = 1;
                CameraMain.orthographic = false;
                
                GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
                for(int i = 0; i < obstacles.Length; i++)
                {
                    
                    if(Physics.Raycast(Player.transform.position, new Vector3(0, -1, 0), out RaycastHitObject, 1f))
                    {
                        GameObject hitParent;

                        if (RaycastHitObject.collider.transform.parent != null)
                        {
                            hitParent = RaycastHitObject.transform.parent.gameObject;
                        }
                        else
                        {
                            hitParent = RaycastHitObject.collider.gameObject;
                        }
                    

                        Debug.Log("Raycast hit: " + hitParent.name);
                        if(hitParent == obstacles[i])
                        {
                            Debug.Log("Ground detected! Moving player to the origin.");
                            CharacterController cc = Player.GetComponent<CharacterController>();
                            cc.enabled = false;
                            Vector3 playerpos = Player.transform.position;
                            Player.transform.position = new Vector3(playerpos.x, playerpos.y, originalPositions[i].z);
                            cc.enabled = true;
                        }
                        
                    }
                    obstacles[i].transform.position = originalPositions[i];
                    obstacles[i].transform.localScale = originalScales[i];
                }

            }
            else
            {
                Camera2D.Priority = 1;
                Camera3D.Priority = 0;
                CameraMain.orthographic = true;
                
                GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
                foreach(GameObject obstacle in obstacles)
                {
                    Vector3 pos = obstacle.transform.position;
                    Vector3 scale = obstacle.transform.localScale;
                    obstacle.transform.position = new Vector3(pos.x, pos.y, Reference.transform.position.z);
                    obstacle.transform.localScale = new Vector3(scale.x, scale.y, 20f);
                }
               
            }
            isView2D = !isView2D;
        }
        
    }
}
