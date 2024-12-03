using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float Speed = 5f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;
    public Transform cam;
    public Transform player;
    private Vector3 scale = new Vector3(1f, 1f, 1f);
    private Vector3 scaleSquished = new Vector3(1f, 0.2f, 1f);
    Vector3 velocity;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;
    public Transform groundCheck;
    public float groundDistance;
    public LayerMask groundMask;
    bool isGrounded;
    public CinemachineCamera Camera2D;
    
    // Initialisation
    void Start()
    {
        Debug.Log("PlayerMovement Initialisation");
    }
    
    // Update is called once per frame
    void Update()
    {
        float MovementX = Input.GetAxisRaw("Horizontal");
        float MovementZ = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(MovementX, 0f, MovementZ).normalized;
        
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            if (Camera2D.Priority == 1)
            {
                // When in 2D, prevent player from walking forwards or backwards
                Vector3 xUnit = new Vector3(1, 0, 0);
                controller.Move(Vector3.Project(moveDir, xUnit).normalized * Speed * Time.deltaTime);
            }
            else
            {
                controller.Move(moveDir.normalized * Speed * Time.deltaTime);                
            }
        }
        
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && isGrounded)
        {
            StartCoroutine(Squished());
        }
    }

    IEnumerator Squished()
    {
        player.transform.localScale = scaleSquished;
        Speed = 2.5f;
        yield return new WaitForSeconds(0.5f);
        player.transform.localScale = scale;
        Speed = 5f;
    }
    
    // Update for physics
    void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
