using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    // Constants for player movement
    private float speed = 5f; // Player speed
    private float gravity = -30f; // Gravity constant
    private float jumpHeight = 2.2f; // Height for jumping
    private float smoothTurningTime = 0.1f; // Time it takes for the player to turn in a different direction
    private Vector3 scaleSquished = new Vector3(1.5f, 0.5f, 1.5f); // Player scale when squished
    float playerVelocity; // Player speed (used for turn around calculations)
    Vector3 velocity;
    
    // Game objects
    public CharacterController controller; // Player controller
    public Transform mainCamera; // Main camera
    public CinemachineCamera Camera2D; // 2D camera
    public Transform player; // Player
    
    // Variables for ground
    private float groundDistance = 0.2f;
    public Transform groundCheck;
    public LayerMask groundMask;
    bool isGrounded;

    public float clearDistance;
    public LayerMask clearMask;
    bool isCleared;
	
    // Variables for spikes
    private float spikeDistance = 0.77f;
    public LayerMask spikeMask;
    bool isSpiked;

    // Variables for ceilings
    private float ceilingDistance = 0.6f;
    public Transform ceilingCheck;
    public LayerMask ceilingMask;
    bool hasCeiling;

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
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref playerVelocity, smoothTurningTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            if (Camera2D.Priority == 1) // When in 2D, prevent player from walking forwards or backwards
            {
                Vector3 xUnit = new Vector3(1, 0, 0);
                controller.Move(Vector3.Project(moveDir, xUnit).normalized * speed * Time.deltaTime);
            }
            else
            {
                controller.Move(moveDir.normalized * speed * Time.deltaTime);                
            }
        }
        
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            StartCoroutine(Squished());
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

    IEnumerator Squished()
    {
        player.transform.localScale = scaleSquished;
        speed = 2.5f;
        controller.radius = .05f;
        controller.height = .2f;
        controller.center = new Vector3(0f, -.2f, 0f);
        hasCeiling = true;
        
        while (hasCeiling) // Wait for no ceiling before unsquishing
        {
            hasCeiling = Physics.CheckSphere(ceilingCheck.position, ceilingDistance, ceilingMask);
            yield return null;
        }
        
        yield return new WaitForSeconds(.5f);
        player.transform.localScale = new Vector3(1f, 1f, 1f);
        speed = 5f;
        controller.radius = .4f;
        controller.height = .9f;
        controller.center = new Vector3(0f, 0f, 0f);
    }
    
    // Update routine for physics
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
        speed = 0f;
        yield return new WaitForSeconds(waitTime);
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
        speed = 5f;
    }
}
