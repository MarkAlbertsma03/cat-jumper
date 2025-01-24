using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;
using NUnit.Framework;

public class PlayerMovement : MonoBehaviour
{
    // Constants for player movement
    private float speed = 5f; // Player speed
    private float gravity = -30f; // Gravity constant
    private float jumpHeight = 2.5f; // Height for jumping
    private float smoothTurningTime = 0.1f; // Time it takes for the player to turn in a different direction
    private Vector3 scaleSquished = new Vector3(1.5f, 0.5f, 1.5f); // Player scale when squished
    float playerVelocity; // Player speed (used for turn around calculations)
    public Vector3 velocity;
    
    // Game objects
    public CharacterController controller; // Player controller
    public Transform mainCamera; // Main camera
    public CinemachineCamera Camera2D; // 2D camera
    public Transform player; // Player
    
    // Variables for ground
    private float groundDistance = 0.5f;
    public Transform groundCheck1;
    public Transform groundCheck2;
    public Transform groundCheck3;
    public Transform groundCheck4;
    public Transform groundCheckSquished;
    public LayerMask groundMask;

    public float clearDistance;
    public LayerMask clearMask;
    bool isCleared;

    // Variables for ceilings
    private float ceilingDistance = 0.5f;
    public Transform ceilingCheck;
    bool hasCeiling;

    public float waitTime = 1f;
    // Variables for Life Count
    public GameObject LACDD;
    public bool IsDead = false;
    bool isSquished;

    public GameObject KT;
    public TransitionScript TS;
    
    public LayerMask noFallMask;
	
	// Sounds
	public PlayerSounds playerSounds;
    private AudioSource squishSound;
    private AudioSource unsquishSound;
	
    // Initialisation
    void Start()
    {
        LACDD = GameObject.Find("LivesAndCoinsDD");
        KT = GameObject.Find("KT");
        TS = KT.GetComponent<TransitionScript>();
        Debug.Log("PlayerMovement Initialisation");
        AudioSource[] sounds = GetComponents<AudioSource>();
        squishSound = sounds[0];
        unsquishSound = sounds[1];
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
                controller.Move(speed * Time.deltaTime * Vector3.Project(moveDir, xUnit).normalized);
            }
            else
            {
                controller.Move(speed * Time.deltaTime * moveDir.normalized);          
            }
        }
        
        if (isSquished)
        {
            bool isGroundedSquished = Physics.Raycast(groundCheckSquished.position, Vector3.down, groundDistance, groundMask);
            if (Input.GetButtonDown("Jump") && isGroundedSquished)
            {
                velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            if (Input.GetButtonDown("Jump") && IsGrounded())
            {
                velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isSquished)
        {
            StartCoroutine(Squished());
        }
		
        if (groundCheck1.position.y < -3 && !IsDead)
        {
            IsDead = true;
            StartCoroutine(KillRoutine(waitTime));
        }

        isCleared = Physics.CheckSphere(groundCheck1.position, clearDistance, clearMask);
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
        isSquished = true;
        player.transform.localScale = scaleSquished;
        speed = 2.5f;
        controller.radius = .05f;
        controller.height = .2f;
        controller.center = new Vector3(0f, -.2f, 0f);
        hasCeiling = true;

        squishSound.Play();
        
        yield return new WaitForSeconds(.5f);
        
        while (hasCeiling) // Wait for no ceiling before unsquishing
        {
            hasCeiling = Physics.Raycast(ceilingCheck.position, Vector3.up, ceilingDistance);
            yield return null;
        }
        
        yield return new WaitForSeconds(.5f);

        unsquishSound.Play();
        
        player.transform.localScale = new Vector3(1f, 1f, 1f);
        speed = 5f;
        controller.radius = .16f;
        controller.height = .65f;
        controller.center = new Vector3(0f, 0f, 0f);
        isSquished = false;
    }
    
    // Update routine for physics
    void FixedUpdate()
    {
        if (IsGrounded() && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        if (velocity.y < -30f)
        {
            velocity.y = -30f;
        }
        
        if (velocity.y > 8.5f)
		{
            velocity.y = 8.5f;
		}
		
        controller.Move(velocity * Time.deltaTime);
    }

    public IEnumerator KillRoutine(float waitTime)
    {
        if (IsDead)
        {
			playerSounds.PlayDeathSound();
            LivesAndCoinsScript LAC = LACDD.GetComponent<LivesAndCoinsScript>();
            LAC.LoseLife();
            speed = 0f;

            TS.StartCoroutine(TS.LevelEnd());
            yield return new WaitForSeconds(waitTime);

            if (LAC.gameOver == false)
            {
                int currentScene = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(currentScene);
                
                speed = 5f;
                IsDead = false;
            }
            else
            {
                SceneManager.LoadScene(0);
                LAC.gameOver = false;
            }
        }
    }

    public bool IsGrounded()
    {
        return Physics.Raycast(groundCheck1.position, Vector3.down, groundDistance, groundMask) ||
               Physics.Raycast(groundCheck2.position, Vector3.down, groundDistance, groundMask) ||
               Physics.Raycast(groundCheck3.position, Vector3.down, groundDistance, groundMask) ||
               Physics.Raycast(groundCheck4.position, Vector3.down, groundDistance, groundMask);
    }
    
    public bool IsOnNoFallMask()
    {
        return Physics.Raycast(groundCheck1.position, Vector3.down, groundDistance, noFallMask) ||
               Physics.Raycast(groundCheck2.position, Vector3.down, groundDistance, noFallMask) ||
               Physics.Raycast(groundCheck3.position, Vector3.down, groundDistance, noFallMask) ||
               Physics.Raycast(groundCheck4.position, Vector3.down, groundDistance, noFallMask);
    }
}
