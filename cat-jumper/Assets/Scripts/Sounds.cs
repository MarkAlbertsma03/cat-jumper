using System;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    private AudioSource AudioWalking;
    private AudioSource AudioJumping;
    public PlayerMovement mov;
    void Start()
    {
        AudioSource[] Sources = GetComponents<AudioSource>();
        AudioWalking = Sources[0];
        AudioJumping = Sources[1];
    }

    void Update()
    {
        if (IsWalking() && mov.IsGrounded() && !AudioWalking.isPlaying)
        {
            AudioWalking.Play();
        }
        if (!IsWalking() && AudioWalking.isPlaying || !mov.IsGrounded())
        {
            AudioWalking.Stop();
        }

        if (Input.GetButtonDown("Jump") && mov.IsGrounded() && !AudioJumping.isPlaying)
        {
            AudioJumping.Play();
        }

    }

    bool IsWalking()
    {
        float MovementX = Input.GetAxisRaw("Horizontal");
        float MovementZ = Input.GetAxisRaw("Vertical");
        if (Math.Abs(MovementX) > 0 || Math.Abs(MovementZ) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
