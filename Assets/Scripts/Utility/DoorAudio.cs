using UnityEngine;

public class DoorAudio : MonoBehaviour
{
    [Header("Components")]
    private AudioSource doorSource;
    ParticleSystem doorFx; // Not currently in use - for future stuff

    [Header("Sounds")]
    public AudioClip doorOpen;
    public AudioClip doorClose;

    //private bool visualize = false; // Not currently used

    public void Awake()
    {
        doorSource = GetComponent<AudioSource>();
        // Not currently in use - for future stuff
        //doorFx = GetComponent<ParticleSystem>();
    }

    public void DoorOpen()
    {
        doorSource.PlayOneShot(doorOpen);
    }

    public void DoorClose()
    {
        doorSource.PlayOneShot(doorClose);
    }
}