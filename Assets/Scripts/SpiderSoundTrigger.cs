using UnityEngine;

public class SpiderSoundTrigger : MonoBehaviour
{
    public AudioSource[] audioSources;
    public bool isDead = false;

    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        if (other.CompareTag("Player"))
        {
            foreach (AudioSource source in audioSources)
            {
                if (!source.isPlaying)
                {
                    source.Play();
                }
            }
        }
    }
}
