using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float walkingForce;
    public float jumpingForce;
    
    void Start()
    {
        Debug.Log("PlayerMovement Initialisation");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // Update for physics
    void FixedUpdate()
    {
        if (Input.GetKey("w"))
        {
            rb.AddForce(0, 0, walkingForce * Time.deltaTime, ForceMode.VelocityChange);
        }
        
        if (Input.GetKey("a"))
        {
            rb.AddForce(-walkingForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        
        if (Input.GetKey("s"))
        {
            rb.AddForce(0, 0, -walkingForce * Time.deltaTime, ForceMode.VelocityChange);
        }
        
        if (Input.GetKey("d"))
        {
            rb.AddForce(walkingForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

        if (Input.GetKey("space"))
        {
            rb.AddForce(0, jumpingForce * Time.deltaTime, 0);
        }
    }
}
