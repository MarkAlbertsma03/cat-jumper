using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float Speed = 10f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;
    public Transform cam;
    public CinemachineCamera Camera2D;
    Vector3 velocity;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float groundDistance;
    public LayerMask groundMask;
    bool isGrounded;
    
    public float spikeDistance;
    public LayerMask spikeMask;
    bool isSpiked;

    public float clearDistance;
    public LayerMask clearMask;
    bool isCleared;

    public float waitTime = 1f;
    public Vector3 startPos;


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
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity,
                turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            // Project move direction on x axis when in 2D mode
            if (Camera2D.Priority == 1)
            {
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

        isSpiked = Physics.CheckSphere(groundCheck.position, spikeDistance, spikeMask);
        if (isSpiked)
        {
            StartCoroutine(KillRoutine(waitTime));
        }
        
        if (groundCheck.position.y < -3)
        {
            StartCoroutine(KillRoutine(waitTime));
        }

        isCleared = Physics.CheckSphere(groundCheck.position, clearDistance, clearMask);
        if (isCleared)
        {
            Debug.Log("CLEARED");
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            //SceneManager.LoadScene("Joggy's level");
            isCleared = false;
        }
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

    private IEnumerator KillRoutine(float waitTime)
    {
        Speed = 0f;
        yield return new WaitForSeconds(waitTime);
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
        Speed = 10f;
    }
}
