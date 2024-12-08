using UnityEditor.Callbacks;
using UnityEngine;
using Unity.Cinemachine;
using UnityEditor.Experimental.GraphView;

public class RigidbodyMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 direction;
    public float speed = 5f;
    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;
    public Transform cam;
    public CinemachineCamera Camera2D;
    public LayerMask groundMask;
    public Transform groundCheck;
    public float groundDistance =0.2f;
    public float raycastDistance = 1f;
    bool isGrounded;
    public float jumpHeight = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public bool IsGrounded()
        {
            RaycastHit hit;
            return Physics.BoxCast(groundCheck.position, new Vector3(3f,3f,3f), Vector3.down, out hit, transform.rotation, raycastDistance, groundMask);
        }
    void Update()
    {
        direction = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
        Debug.DrawRay(groundCheck.position, Vector3.down * raycastDistance, Color.red);
        
        
    }
    void FixedUpdate()
    {
        if(direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, -92.908f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, -92.908f) * Vector3.forward;
            rb.MovePosition(transform.position + moveDir * speed * Time.deltaTime); 
        }
        
        if(Physics.CheckSphere(groundCheck.position, groundDistance, groundMask))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
        }
        // float MovementX = Input.GetAxisRaw("Horizontal");
        // float MovementZ = Input.GetAxisRaw("Vertical");
        // Vector3 direction = new Vector3(MovementX, 0f, MovementZ).normalized;
        // rb.linearVelocity = direction * speed;
        // if (direction.magnitude >= 0.1f)
        // {
        //     float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
        //     float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
        //     transform.rotation = Quaternion.Euler(0f, angle, -92.908f);
            
        //     Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        //     // Project move direction on x axis when in 2D mode
        //     if (Camera2D.Priority == 1)
        //     {
        //         Vector3 xUnit = new Vector3(1, 0, 0);
        //         rb.MovePosition(transform.position + Vector3.Project(moveDir, xUnit).normalized * speed * Time.deltaTime);
        //     }
        //     else
        //     {
        //         rb.MovePosition(transform.position + moveDir.normalized * speed * Time.deltaTime);                
        //     }
        // }
        
    }
}
