using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform player;
    public float turningMagnitude = 10f;
    
    void Start()
    {
        Debug.Log("CameraMovement Initialisation");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("CameraMovement Updating");
    }
}