using System;
using UnityEngine;

public class CatAnimation : MonoBehaviour
{
    Animator animator;
    public PlayerMovement mov;
    
    void Start()
    {
        animator = GetComponent<Animator>();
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
        
        
        if (mov.velocity.y < -10f && !mov.IsOnNoFallMask())
        {
            animator.SetBool("IsFalling", true);
        }
        else
        {
            animator.SetBool("IsFalling", false);
        }
    }
}
