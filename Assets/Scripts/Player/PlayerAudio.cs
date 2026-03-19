using System.Diagnostics;
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Components")]
    Animator animator;
    PlayerLocomotion playerLocomotion;
    public AudioSource footstepSource;
    ParticleSystem footstepFx; // Not currently in use - for future stuff

    //[Header("Settings")]
    //public AudioClip[] footstepSounds;

    //private bool visualize = false; // Not currently used

    public void Awake()
    {
        animator = GetComponent<Animator>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        // Not currently in use - for future stuff
        //footstepFx = GetComponent<ParticleSystem>();
    }

    public void Footstep()
    {
      
        //// Not currently in use - for future stuff
        //if (visualize)
        //{
        //    footstepFx.Emit(1);
        //}

        // Only play footstep if on the ground
        if (playerLocomotion.isGrounded)
        {
            footstepSource.Play();
        }
    }
}
