using System;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    public AudioSource WalkingSound;
    public AudioClip clip;
    void Start()
    {
        WalkingSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        
        if (IsWalking() && WalkingSound.isPlaying == false)
        {
            WalkingSound.clip = clip;
            WalkingSound.Play();
        }
        if (!IsWalking() && WalkingSound.isPlaying == true)
        {
            WalkingSound.Stop();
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
