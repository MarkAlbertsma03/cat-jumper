using System;
using UnityEngine;

public class Animation : MonoBehaviour
{
    Animator animator;
    public PlayerMovement mov;
    float StartingVelocity;
    void Start()
    {
        StartingVelocity = mov.velocity.y;
        animator = GetComponent<Animator>();
         Debug.Log(StartingVelocity);
    }

    // Update is called once per frame
    void Update()
    {
        float MovementX = Input.GetAxisRaw("Horizontal");
        float MovementZ = Input.GetAxisRaw("Vertical");
        if (Math.Abs(MovementX) > 0 || Math.Abs(MovementZ) > 0)
        {
            animator.SetBool("IsWalking", true);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
        Debug.Log(mov.velocity.y);
        if (Input.GetButtonDown("Jump") && mov.IsGrounded())
        {
            animator.SetTrigger("JumpTrigger");
        }
       
        if (!mov.IsGrounded())
        {
            animator.SetBool("IsGrounded", false);
        }
        else
        {
            animator.SetBool("IsGrounded", true);
        }
        {
            animator.SetTrigger("JumpToIdle");
        }
        if (mov.velocity.y < -10f)
        {
            animator.SetBool("IsFalling", true);
        }
        else
        {
            animator.SetBool("IsFalling", false);
        }
    }
}
