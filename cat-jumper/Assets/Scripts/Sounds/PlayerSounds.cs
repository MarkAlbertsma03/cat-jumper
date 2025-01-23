using System;
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private AudioSource walkSound;
    private AudioSource jumpSound;
    private AudioSource deathSound;
    public PlayerMovement playerMovement;
    public float lowestJumpPitch;
    public float highestJumpPitch;
    
    void Start()
    {
        AudioSource[] sounds = GetComponents<AudioSource>();
        walkSound = sounds[0];
        jumpSound = sounds[1];
        deathSound = sounds[2];
    }

    void Update()
    {
        // Play walking sounds
        if (IsWalking() && !walkSound.isPlaying)
        {
            walkSound.Play();
        }
        
        // Stop walking sounds
        if (!IsWalking() && walkSound.isPlaying || !playerMovement.IsGrounded())
        {
            walkSound.Stop();
        }

        // Play jump sound with variation
        if (Input.GetButtonDown("Jump") && playerMovement.IsGrounded() && !jumpSound.isPlaying)
        {
            jumpSound.pitch = UnityEngine.Random.Range(lowestJumpPitch, highestJumpPitch);
            jumpSound.Play();
        }

        if (playerMovement.IsDead)
        {
            deathSound.Play();
        }
    }

    public bool IsWalking()
    {
        float xMovement = Input.GetAxisRaw("Horizontal");
        float zMovement = Input.GetAxisRaw("Vertical");

        if (Math.Abs(xMovement) > 0 || Math.Abs(zMovement) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
