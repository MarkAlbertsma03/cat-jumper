using System;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    public PlayerMovement mov;

    private AudioSource walkSound;
    private AudioSource jumpSound;
    
    void Start()
    {
        AudioSource[] Sources = GetComponents<AudioSource>();
        walkSound = Sources[0];
        jumpSound = Sources[1];
    }

    void Update()
    {
        float randomPitch = UnityEngine.Random.Range(.9f, 1.1f);
        
        if (IsWalking() && mov.IsGrounded() && !walkSound.isPlaying)
        {
            walkSound.Play();
        }
        
        if (!IsWalking() && walkSound.isPlaying || !mov.IsGrounded())
        {
            walkSound.Stop();
        }

        if (Input.GetButtonDown("Jump") && mov.IsGrounded() && !jumpSound.isPlaying)
        {
            jumpSound.pitch = randomPitch;
            jumpSound.Play();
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
